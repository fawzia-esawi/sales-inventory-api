using Dapper;
using MediatR;
using SalesInventory.Api.Database;
using SalesInventory.Api.Exceptions;

namespace SalesInventory.Api.Features.Auth;

public record GetCurrentUserQuery(long UserId) : IRequest<CurrentUserResult>;

public record CurrentUserResult(
    long Id,
    string FullName,
    string Username,
    IReadOnlyList<string> Permissions);

internal class CurrentUserRow
{
    public long Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class GetCurrentUserHandler : IRequestHandler<GetCurrentUserQuery, CurrentUserResult>
{
    private readonly IDbConnectionFactory _factory;
    private readonly IMediator _mediator;

    public GetCurrentUserHandler(IDbConnectionFactory factory, IMediator mediator)
    {
        _factory = factory;
        _mediator = mediator;
    }

    public async Task<CurrentUserResult> Handle(
        GetCurrentUserQuery request,
        CancellationToken cancellationToken)
    {
        await using var conn = await _factory.CreateConnectionAsync(cancellationToken);

        var user = await conn.QuerySingleOrDefaultAsync<CurrentUserRow>(new CommandDefinition(
            "SELECT Id, FullName, Username, IsActive FROM Users WHERE Id = @UserId;",
            new { request.UserId },
            cancellationToken: cancellationToken));

        if (user is null || !user.IsActive)
            throw new UnauthorizedException("User is not authorized.");

        var permissions = await _mediator.Send(
            new GetEffectivePermissionsQuery(user.Id), cancellationToken);

        return new CurrentUserResult(user.Id, user.FullName, user.Username, permissions);
    }
}