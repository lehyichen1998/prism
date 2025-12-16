using Blueberry.Prism.Api.Application.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

namespace Blueberry.Prism.Api.Extensions;

public static class PrismCollectionExtensions
{
    private static readonly List<string> Permissions =
        new()
        {
            "tradingSymbols:swaps:update",
            "tradingSymbols:holidaySetup:update",
            "tradingSymbols:sessions:update",
            "auditLogs:view",
            "tradingServers:update",
            "liquidities:dashboard:view",
            "liquidities:symbolMappings:view",
            "liquidities:symbolMappings:create",
            "liquidities:symbolMappings:update",
            "liquidities:symbolMultipliers:view",
            "liquidities:symbolMultipliers:create",
            "liquidities:symbolMultipliers:update",
            "liquidities:alerts:create",
            "reports:eod:view",
            "interest:view",
            "interest:add",
            "interest:delete"
        };

    public static void AddPrismAuthentication(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var authBuilder = services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme);
        authBuilder.AddJwtBearer(options =>
        {
            options.Authority = configuration["Auth0Config:Auth0Domain"];
            options.Audience = configuration["Auth0Config:Audience"];
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                RequireAudience = true,
            };
        });

        services.AddAuthorization(options =>
        {
            var defaultAuthorizationPolicyBuilder = new AuthorizationPolicyBuilder(
                JwtBearerDefaults.AuthenticationScheme
            );
            defaultAuthorizationPolicyBuilder =
                defaultAuthorizationPolicyBuilder.RequireAuthenticatedUser();
            options.DefaultPolicy = defaultAuthorizationPolicyBuilder.Build();
        });

        foreach (var permission in Permissions)
        {
            services.AddAuthorization(options =>
            {
                options.AddPolicy(
                    permission,
                    policy => policy.Requirements.Add(new PrismPermissionRequirement(permission))
                );
            });
        }

        services.AddSingleton<IAuthorizationHandler, PrismPermissionHandler>();
    }
}
