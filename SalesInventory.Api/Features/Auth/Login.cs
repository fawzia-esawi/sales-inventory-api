using Dapper;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using SalesInventory.Api.Database;
using SalesInventory.Api.Exceptions;
using SalesInventory.Api.Interfaces;

namespace SalesInventory.Api.Features.Auth;

public record LoginCommand(string Username, string Password) : IRequest<LoginResult>;

public record LoginResult(string Token, DateTime ExpiresAt);

public class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Password).NotEmpty().MaximumLength(200);
    }
}

internal class LoginUserRow
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class LoginHandler : IRequestHandler<LoginCommand, LoginResult>
{
    private const string InvalidCredentials = "Invalid username or password.";
    private static readonly PasswordHasher<string> Hasher = new();

    private readonly IDbConnectionFactory _factory;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly ILogger<LoginHandler> _logger;

    public LoginHandler(
        IDbConnectionFactory factory,
        IJwtTokenGenerator tokenGenerator,
        ILogger<LoginHandler> logger)
    {
        _factory = factory;
        _tokenGenerator = tokenGenerator;
        _logger = logger;
    }

    public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        await using var conn = await _factory.CreateConnectionAsync(cancellationToken);

        var user = await conn.QuerySingleOrDefaultAsync<LoginUserRow>(new CommandDefinition(
            "SELECT Id, Username, PasswordHash, IsActive FROM Users WHERE Username = @Username;",
            new { request.Username },
            cancellationToken: cancellationToken));

        // Same message for an unknown user and a wrong password.
        if (user is null)
        {
            _logger.LogWarning("Failed login attempt for {Username}", request.Username);
            throw new UnauthorizedException(InvalidCredentials);
        }

        var verification = Hasher.VerifyHashedPassword(user.Username, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Failed login attempt for {Username}", request.Username);
            throw new UnauthorizedException(InvalidCredentials);
        }

        // Checked after the password, so the status of an account is not revealed to anyone without the password.
        if (!user.IsActive)
        {
            _logger.LogWarning("Login rejected for inactive account {Username}", user.Username);
            throw new ForbiddenException("This account is disabled.");
        }

        var (token, expiresAt) = _tokenGenerator.Generate(user.Id, user.Username);

        _logger.LogInformation("User logged in: {Username}", user.Username);
        return new LoginResult(token, expiresAt);
    }
}