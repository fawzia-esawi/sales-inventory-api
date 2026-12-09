using FluentValidation;
using SalesInventory.Api.Database;
using Serilog;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Api.Behaviors;
using SalesInventory.Api.Common;
using SalesInventory.Api.Middlewares;

DotNetEnv.Env.Load();

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();

    var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
        ?? throw new InvalidOperationException("DB_CONNECTION_STRING is not set. Check your .env file.");

    builder.Services.AddSingleton<IDbConnectionFactory>(new DbConnectionFactory(connectionString));

    builder.Services.AddControllers()
        .ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(e => e.Value?.Errors.Count > 0)
                    .SelectMany(e => e.Value!.Errors.Select(x =>
                        string.IsNullOrWhiteSpace(x.ErrorMessage)
                            ? $"Invalid value for '{e.Key}'."
                            : x.ErrorMessage))
                    .ToList();

                return new BadRequestObjectResult(new ErrorResponse
                {
                    Message = "Validation failed.",
                    Errors = errors
                });
            };
        });
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    builder.Services.AddMediatR(cfg =>
    {
        cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
        cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
    });
    builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);
    builder.Services.AddSingleton<MigrationRunner>();
    builder.Services.AddSingleton<AdminSeeder>();

    var app = builder.Build();

    await app.Services.GetRequiredService<MigrationRunner>().RunAsync();
    await app.Services.GetRequiredService<AdminSeeder>().SeedAsync();

    using (var scope = app.Services.CreateScope())
    {
        var factory = scope.ServiceProvider.GetRequiredService<IDbConnectionFactory>();
        await using var conn = await factory.CreateConnectionAsync();
        Log.Information("Database connection OK: {Db}", conn.Database);
    }

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseSerilogRequestLogging();
    app.UseMiddleware<ExceptionHandlingMiddleware>();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}