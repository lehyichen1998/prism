using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Blueberry.Prism.Api.Middleware;

public class ExceptionHandlerMiddleware : IMiddleware
{
    private readonly ILogger _logger;

    public ExceptionHandlerMiddleware(ILogger<ExceptionHandlerMiddleware> logger)
    {
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var requestBody = string.Empty;

        try
        {
            if (
                context.Request.ContentType != null
                && !context.Request.ContentType.Contains("application/json")
            )
            {
                // Do not attempt to read the body for non-json requests
                await next(context);
                return;
            }

            context.Request.EnableBuffering();

            using (
                var reader = new StreamReader(
                    context.Request.Body,
                    Encoding.UTF8,
                    false,
                    leaveOpen: true
                )
            )
            {
                requestBody = await reader.ReadToEndAsync();
                requestBody = MaskPasswordInBody(requestBody);
                context.Request.Body.Position = 0;
            }

            await next(context);
        }
        catch (Exception exception)
        {
            var user = context.User;
            string? username = null;

            if (user?.Identity?.IsAuthenticated == true)
                username =
                    user.Claims.FirstOrDefault(c => c.Type == "username")?.Value
                    ?? user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

            var (status, message) = MapExceptionToResponse(exception);

            context.Response.StatusCode = (int)status;

            if (status is HttpStatusCode.InternalServerError)
            {
                _logger.LogError(
                    "Error executing {Context}: {Message} {Trace} for {Username} {RequestBody}",
                    context.Request.Path,
                    message,
                    exception.StackTrace,
                    username ?? "",
                    requestBody
                );
            }

            await context.Response.WriteAsync(message);
        }
    }

    private (HttpStatusCode, string) MapExceptionToResponse(Exception exception)
    {
        var message = exception.Message;

        return exception switch
        {
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, message),
            ArgumentNullException => (HttpStatusCode.BadRequest, message),
            ArgumentException => (HttpStatusCode.BadRequest, message),
            InvalidOperationException => (HttpStatusCode.BadRequest, message),
            _ => (HttpStatusCode.InternalServerError, message),
        };
    }

    private string MaskPasswordInBody(string body)
    {
        if (string.IsNullOrEmpty(body))
            return body;

        var jsonDoc = JsonDocument.Parse(body);
        var jsonElement = jsonDoc.RootElement;
        var regex = new Regex("password", RegexOptions.IgnoreCase);

        if (jsonElement.ValueKind == JsonValueKind.Object)
        {
            var jsonObject = JsonSerializer.Deserialize<Dictionary<string, object>>(body);

            if (jsonObject is null)
                return string.Empty;

            foreach (var key in jsonObject.Keys.ToList())
                if (regex.IsMatch(key))
                    jsonObject[key] = "****";
            return JsonSerializer.Serialize(jsonObject);
        }

        return body;
    }
}
