using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace Blueberry.Prism.Api.Infrastructure.Webhooks.BlueberryWebhook;

public class BlueberryWebhookValidator : IMiddleware
{
    private const string HeaderKey = "X-Hookdeck-Signature";
    private readonly string _signingKey;

    public BlueberryWebhookValidator(IOptionsMonitor<BlueberryWebhookConfig> options)
    {
        _signingKey = options.CurrentValue.SigningKey;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var endpoint = context.GetEndpoint();

        if (endpoint?.Metadata.GetMetadata<UseBlueberryWebhookVerification>() == null)
        {
            await next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(HeaderKey, out var signature))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Signature was not provided.");
            return;
        }

        context.Request.EnableBuffering();
        string requestBody;
        using (var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true))
        {
            requestBody = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;
        }

        var isValid = VerifySignature(requestBody, signature.FirstOrDefault() ?? string.Empty);
        if (!isValid)
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Invalid Signature.");
            return;
        }

        await next(context);
    }

    private bool VerifySignature(string requestBody, string signature)
    {
        HMACSHA256 hmac = new(Encoding.UTF8.GetBytes(_signingKey));
        string hash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(requestBody)));
        return hash.Equals(signature);
    }
}
