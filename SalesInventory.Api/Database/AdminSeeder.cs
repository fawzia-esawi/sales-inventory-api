using Dapper;
using Microsoft.AspNetCore.Identity;

namespace SalesInventory.Api.Database;

public class AdminSeeder
{
    private readonly IDbConnectionFactory _factory;
    private readonly ILogger<AdminSeeder> _logger;

    public AdminSeeder(IDbConnectionFactory factory, ILogger<AdminSeeder> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        await using var conn = await _factory.CreateConnectionAsync(ct);

        var usersCount = await conn.ExecuteScalarAsync<long>(
            new CommandDefinition("SELECT COUNT(*) FROM Users", cancellationToken: ct));

        if (usersCount > 0)
        {
            _logger.LogInformation("Users already exist, admin seed skipped");
            return;
        }

        var password = Environment.GetEnvironmentVariable("ADMIN_PASSWORD");
        if (string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("ADMIN_PASSWORD is not set. Check your .env file.");

        var username = Environment.GetEnvironmentVariable("ADMIN_USERNAME");
        if (string.IsNullOrWhiteSpace(username))
            username = "admin";

        var fullName = Environment.GetEnvironmentVariable("ADMIN_FULL_NAME");
        if (string.IsNullOrWhiteSpace(fullName))
            fullName = "System Admin";

        var passwordHash = new PasswordHasher<string>().HashPassword(username, password);

        await using var tx = await conn.BeginTransactionAsync(ct);

        var userId = await conn.ExecuteScalarAsync<long>(new CommandDefinition(@"
            INSERT INTO Users (FullName, Username, PasswordHash, IsActive)
            VALUES (@fullName, @username, @passwordHash, 1);
            SELECT LAST_INSERT_ID();",
            new { fullName, username, passwordHash },
            transaction: tx, cancellationToken: ct));

        await conn.ExecuteAsync(new CommandDefinition(@"
            INSERT INTO UserPermissionGroups (UserId, GroupId)
            SELECT @userId, Id FROM PermissionGroups;",
            new { userId }, transaction: tx, cancellationToken: ct));

        await conn.ExecuteAsync(new CommandDefinition(@"
            INSERT INTO UserPermissions (UserId, PermissionId)
            SELECT @userId, p.Id
            FROM Permissions p
            WHERE NOT EXISTS (
                SELECT 1 FROM PermissionGroupPermissions gp WHERE gp.PermissionId = p.Id);",
            new { userId }, transaction: tx, cancellationToken: ct));

        await tx.CommitAsync(ct);

        _logger.LogInformation("First admin user created: {Username}", username);
    }
}