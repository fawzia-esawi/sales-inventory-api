using Microsoft.AspNetCore.Authorization;

namespace SalesInventory.Api.Authorization;

/// <summary>
/// Requires the logged-in user to have at least ONE of the given permission codes.
/// Put several [HasPermission] attributes on the same endpoint when ALL of them are required.
/// </summary>
public sealed class HasPermissionAttribute : AuthorizeAttribute
{
    public const string PolicyPrefix = "Permission:";

    public HasPermissionAttribute(params string[] permissions)
    {
        if (permissions.Length == 0)
            throw new ArgumentException("At least one permission code is required.", nameof(permissions));

        Policy = PolicyPrefix + string.Join('|', permissions);
    }
}