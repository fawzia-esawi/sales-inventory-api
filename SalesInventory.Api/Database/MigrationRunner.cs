using Dapper;

namespace SalesInventory.Api.Database;

public class MigrationRunner
{
    private readonly IDbConnectionFactory _factory;
    private readonly ILogger<MigrationRunner> _logger;

    public MigrationRunner(IDbConnectionFactory factory, ILogger<MigrationRunner> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    public async Task RunAsync(CancellationToken ct = default)
    {
        await using var conn = await _factory.CreateConnectionAsync(ct);

        await conn.ExecuteAsync(new CommandDefinition(@"
            CREATE TABLE IF NOT EXISTS schema_migrations (
                id INT AUTO_INCREMENT PRIMARY KEY,
                file_name VARCHAR(255) NOT NULL UNIQUE,
                applied_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
            );", cancellationToken: ct));

        var applied = (await conn.QueryAsync<string>(
            new CommandDefinition("SELECT file_name FROM schema_migrations", cancellationToken: ct)))
            .ToHashSet();

        var folder = Path.Combine(AppContext.BaseDirectory, "Database", "Migrations");
        if (!Directory.Exists(folder))
        {
            _logger.LogWarning("Migrations folder not found: {Folder}", folder);
            return;
        }

        var files = Directory.GetFiles(folder, "*.sql")
            .OrderBy(f => Path.GetFileName(f), StringComparer.Ordinal);

        foreach (var file in files)
        {
            var name = Path.GetFileName(file);
            if (applied.Contains(name)) continue;

            _logger.LogInformation("Applying migration {Name}", name);

            var sql = await File.ReadAllTextAsync(file, ct);
            await conn.ExecuteAsync(new CommandDefinition(sql, cancellationToken: ct));
            await conn.ExecuteAsync(new CommandDefinition(
                "INSERT INTO schema_migrations (file_name) VALUES (@name)",
                new { name }, cancellationToken: ct));
        }

        _logger.LogInformation("Database is up to date");
    }
}