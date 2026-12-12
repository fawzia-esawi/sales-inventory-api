using Microsoft.AspNetCore.Authorization;

namespace SalesInventory.Api.Authorization;

public class PermissionRequirement : IAuthorizationRequirement
{
    public IReadOnlyList<string> AnyOf { get; }

    public PermissionRequirement(IEnumerable<string> anyOf)
    {
        AnyOf = anyOf.ToList();
    }
}