using System.Security.Claims;
using SalesInventory.Api.Exceptions;

namespace SalesInventory.Api.Common;

public static class ClaimsPrincipalExtensions
{
    // Returns the id of the logged-in user from the token.
    public static long GetUserId(this ClaimsPrincipal user)
    {
        var raw = user.FindFirstValue("sub") ?? user.FindFirstValue(ClaimTypes.NameIdentifier);

        return long.TryParse(raw, out var id)
            ? id
            : throw new UnauthorizedException("Invalid token.");
    }
}