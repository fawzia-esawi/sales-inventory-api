using Dapper;
using MediatR;
using SalesInventory.Api.Database;

namespace SalesInventory.Api.Features.Auth;

public record GetEffectivePermissionsQuery(long UserId) : IRequest<IReadOnlyList<string>>;

public class GetEffectivePermissionsHandler
    : IRequestHandler<GetEffectivePermissionsQuery, IReadOnlyList<string>>
{
    private readonly IDbConnectionFactory _factory;

    public GetEffectivePermissionsHandler(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<IReadOnlyList<string>> Handle(
        GetEffectivePermissionsQuery request,
        CancellationToken cancellationToken)
    {
        await using var conn = await _factory.CreateConnectionAsync(cancellationToken);

        var codes = await conn.QueryAsync<string>(new CommandDefinition(@"
            SELECT p.Code
            FROM Permissions p
            WHERE p.Id IN (
                SELECT up.PermissionId
                FROM UserPermissions up
                WHERE up.UserId = @UserId
                UNION
                SELECT gp.PermissionId
                FROM UserPermissionGroups ug
                JOIN PermissionGroupPermissions gp ON gp.GroupId = ug.GroupId
                WHERE ug.UserId = @UserId)
            ORDER BY p.Code;",
            new { request.UserId },
            cancellationToken: cancellationToken));

        return codes.ToList();
    }
}