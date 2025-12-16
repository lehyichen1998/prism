using Microsoft.AspNetCore.Authorization;

namespace Blueberry.Prism.Api.Application.Auth;

public class PrismPermissionHandler : AuthorizationHandler<PrismPermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PrismPermissionRequirement requirement
    )
    {
        if (context.User == null)
        {
            return Task.CompletedTask;
        }

        var permissions = context.User.FindAll("permissions").Select(p => p.Value).ToList();

        if (permissions.Any(p => MatchesPermission(p, requirement.Permission)))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }

    private bool MatchesPermission(string tokenPermission, string requiredPermission)
    {
        var tokenParts = tokenPermission.Split(':');
        var requiredParts = requiredPermission.Split(':');

        if (tokenParts.Length != requiredParts.Length)
        {
            return false;
        }

        for (int i = 0; i < tokenParts.Length; i++)
        {
            if (
                tokenParts[i] != requiredParts[i]
                && tokenParts[i] != "*"
                && requiredParts[i] != "*"
            )
            {
                return false;
            }
        }

        return true;
    }
}
