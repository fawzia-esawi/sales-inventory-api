using System.Text;

namespace SalesInventory.Api.Configurations;

public class JwtSettings
{
    public string Secret { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public int ExpiryMinutes { get; init; } = 120;

    public static JwtSettings FromEnvironment()
    {
        var secret = Environment.GetEnvironmentVariable("JWT_SECRET");
        if (string.IsNullOrWhiteSpace(secret) || Encoding.UTF8.GetByteCount(secret) < 32)
            throw new InvalidOperationException(
                "JWT_SECRET is missing or shorter than 32 bytes. Check your .env file.");

        var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER");
        if (string.IsNullOrWhiteSpace(issuer))
            throw new InvalidOperationException("JWT_ISSUER is not set. Check your .env file.");

        var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE");
        if (string.IsNullOrWhiteSpace(audience))
            throw new InvalidOperationException("JWT_AUDIENCE is not set. Check your .env file.");

        var expiry = int.TryParse(Environment.GetEnvironmentVariable("JWT_EXPIRY_MINUTES"), out var minutes)
                     && minutes > 0
            ? minutes
            : 120;

        return new JwtSettings
        {
            Secret = secret,
            Issuer = issuer,
            Audience = audience,
            ExpiryMinutes = expiry
        };
    }
}