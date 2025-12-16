using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;
using Blueberry.Prism.Api.Application.Services;
using Blueberry.Prism.Data.Entities;
using Blueberry.Prism.Data.Enums;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Blueberry.Prism.Api.Application.Filters;

public class AuditLogFilter : IAsyncActionFilter
{
    private readonly IAuditLogService _auditLogService;

    public AuditLogFilter(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next
    )
    {
        var userEmail = GetUserEmailFromContext(context);

        if (context.ActionArguments.TryGetValue("form", out var form))
        {
            if (form is null)
            {
                await next();
                return;
            }

            var formType = form.GetType();
            var targetType = formType
                .Name.Replace("Create", "")
                .Replace("Update", "")
                .Replace("Form", "")
                .Replace("Add", "");
            var jsonDocument = JsonSerializer.SerializeToDocument(
                form,
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    Converters = { new JsonStringEnumConverter() },
                }
            );

            var actionType = MapToAuditActionType(context.ActionDescriptor.RouteValues["action"]);
            var auditLog = new AuditLog
            {
                UserName = userEmail,
                ActionType = actionType,
                TargetType = targetType,
                ActionLog = jsonDocument,
            };
            await _auditLogService.Log(auditLog);
        }

        await next();
    }

    private string? GetUserEmailFromContext(ActionExecutingContext context)
    {
        return context
            .HttpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)
            ?.Value;
    }

    private AuditActionType MapToAuditActionType(string? methodName)
    {
        if (methodName is null)
        {
            return AuditActionType.Update;
        }

        if (methodName.Contains("Update", StringComparison.OrdinalIgnoreCase))
        {
            return AuditActionType.Update;
        }
        else if (methodName.Contains("Create", StringComparison.OrdinalIgnoreCase))
        {
            return AuditActionType.Create;
        }

        return AuditActionType.Update;
    }
}
