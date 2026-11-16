using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace WebShopApi.Security;

public static class Policies
{
    public const string AdminOnly = "AdminOnly";
    public const string OwnerOrAdmin = "OwnerOrAdmin";
    public static int UserId(ClaimsPrincipal user) => int.Parse(user.FindFirstValue(JwtRegisteredClaimNames.Sub)!, System.Globalization.CultureInfo.InvariantCulture);
}

public sealed record OwnedResource(int UserId);
public sealed class OwnerOrAdminRequirement : IAuthorizationRequirement { }

public sealed class OwnerOrAdminHandler : AuthorizationHandler<OwnerOrAdminRequirement, OwnedResource>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context,
        OwnerOrAdminRequirement requirement, OwnedResource resource)
    {
        if (context.User.Identity?.IsAuthenticated == true &&
            (context.User.IsInRole("Admin") || context.User.FindFirstValue(JwtRegisteredClaimNames.Sub) == resource.UserId.ToString(System.Globalization.CultureInfo.InvariantCulture)))
            context.Succeed(requirement);
        return Task.CompletedTask;
    }
}
