# Protecting endpoints with permissions

Every protected endpoint declares the permission it needs with `[HasPermission]`.
The permissions are read from the database on every request (group permissions + individual permissions),
not from the token, so a change to a user's permissions applies immediately.

## Usage

```csharp
using SalesInventory.Api.Authorization;

// One permission
[HttpPost]
[HasPermission(PermissionCodes.ProductCreate)]
public async Task<IActionResult> Create(...) { ... }

// At least ONE of the permissions (OR)
[HttpGet]
[HasPermission(PermissionCodes.InvoiceViewOwn, PermissionCodes.InvoiceViewAll)]
public async Task<IActionResult> List(...) { ... }

// ALL permissions (AND): several attributes
[HttpGet("inventory")]
[HasPermission(PermissionCodes.InventoryAccess)]
[HasPermission(PermissionCodes.LowStockAlertView)]
public async Task<IActionResult> Inventory(...) { ... }
```

Use the constants in `PermissionCodes` (they match the codes seeded in migration 015).
An endpoint that only needs a logged-in user uses `[Authorize]`; a public endpoint uses `[AllowAnonymous]`.

## Responses

All responses use the standard error shape `{ success, timestamp, message, errors }`.

| Situation | Status |
| :--- | :--- |
| No token, invalid or expired token | 401 |
| User is inactive or no longer exists | 401 |
| Logged in but the permission is missing | 403 |

## Rules

- Do not check permissions inside controllers or handlers: use the attribute.
- Rules that depend on the data (for example "only your own invoices") are business rules and belong in the handler.
- The effective permissions query is `GetEffectivePermissionsQuery` (`Features/Auth`).
- Use the permission codes of the specification (section "Frontend Pages" and the API table) for each new endpoint.