using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using SalesInventory.Api.Exceptions;
using SalesInventory.Api.Features.Auth;

namespace SalesInventory.Api.Authorization;

public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    private const string CacheKey = "__EffectivePermissions";

    private readonly IMediator _mediator;

    public PermissionAuthorizationHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        // Not logged in: RequireAuthenticatedUser() already fails the policy (401).
        if (context.User.Identity?.IsAuthenticated != true)
            return;

        var rawId = context.User.FindFirstValue("sub") ?? context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!long.TryParse(rawId, out var userId))
            throw new UnauthorizedException("Invalid token.");

        var httpContext = context.Resource as HttpContext;

        // Several [HasPermission] attributes on one endpoint share one database query per request.
        IReadOnlyList<string>? permissions = null;
        if (httpContext is not null
            && httpContext.Items.TryGetValue(CacheKey, out var cached)
            && cached is IReadOnlyList<string> cachedPermissions)
        {
            permissions = cachedPermissions;
        }

        if (permissions is null)
        {
            // Loads the user and the effective permissions from the database.
            // Throws UnauthorizedException (401) when the user does not exist or is inactive.
            var currentUser = await _mediator.Send(
                new GetCurrentUserQuery(userId),
                httpContext?.RequestAborted ?? CancellationToken.None);

            permissions = currentUser.Permissions;

            if (httpContext is not null)
                httpContext.Items[CacheKey] = permissions;
        }

        if (requirement.AnyOf.Any(code => permissions.Contains(code)))
            context.Succeed(requirement);

        // Otherwise the requirement is not met and ASP.NET returns 403 (written by JwtBearer OnForbidden).
    }
}