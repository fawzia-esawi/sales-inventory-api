namespace SalesInventory.Api.Interfaces;

public interface IJwtTokenGenerator
{
    (string Token, DateTime ExpiresAt) Generate(long userId, string username);
}