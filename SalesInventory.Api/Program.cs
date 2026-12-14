using FluentValidation;
using SalesInventory.Api.Database;
using Serilog;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Api.Behaviors;
using SalesInventory.Api.Common;
using SalesInventory.Api.Middlewares;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SalesInventory.Api.Configurations;
using SalesInventory.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using SalesInventory.Api.Authorization;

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

    var jwtSettings = JwtSettings.FromEnvironment();
    builder.Services.AddSingleton(jwtSettings);
    builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidateAudience = true,
                ValidAudience = jwtSettings.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromSeconds(30)
            };

            options.Events = new JwtBearerEvents
            {
                OnChallenge = async context =>
                {
                    context.HandleResponse();
                    await ErrorResponseWriter.WriteAsync(
                        context.Response, StatusCodes.Status401Unauthorized, "Authentication is required.");
                },
                OnForbidden = context => ErrorResponseWriter.WriteAsync(
                    context.Response, StatusCodes.Status403Forbidden,
                    "You do not have permission to perform this action.")
            };
        });

    builder.Services.AddAuthorization();
    builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
    builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();

    var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                         ?? Array.Empty<string>();
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("Frontend", policy =>
            policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod());
    });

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
    app.UseCors("Frontend");
    app.UseMiddleware<ExceptionHandlingMiddleware>();
    app.UseAuthentication();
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