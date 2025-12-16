using Microsoft.AspNetCore.Authorization;

namespace Blueberry.Prism.Api.Application.Auth;

public class PrismPermissionRequirement(string permission) : IAuthorizationRequirement
{
    public string Permission { get; } = permission;
}
