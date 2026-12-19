using Dapper;
using FluentValidation;
using MediatR;
using SalesInventory.Api.Database;
using SalesInventory.Api.Exceptions;

namespace SalesInventory.Api.Features.Products;

public record GetProductsByCategoryQuery(long CategoryId) : IRequest<IReadOnlyList<ProductResult>>;

public class GetProductsByCategoryValidator : AbstractValidator<GetProductsByCategoryQuery>
{
    public GetProductsByCategoryValidator()
    {
        RuleFor(x => x.CategoryId).GreaterThan(0).WithMessage("categoryId is required.");
    }
}

public class GetProductsByCategoryHandler
    : IRequestHandler<GetProductsByCategoryQuery, IReadOnlyList<ProductResult>>
{
    private readonly IDbConnectionFactory _factory;

    public GetProductsByCategoryHandler(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<IReadOnlyList<ProductResult>> Handle(
        GetProductsByCategoryQuery request,
        CancellationToken cancellationToken)
    {
        await using var conn = await _factory.CreateConnectionAsync(cancellationToken);

        var categoryExists = await conn.ExecuteScalarAsync<long>(new CommandDefinition(
            "SELECT COUNT(*) FROM Categories WHERE Id = @CategoryId;",
            new { request.CategoryId },
            cancellationToken: cancellationToken));

        if (categoryExists == 0)
            throw new NotFoundException("Category not found.");

        var rows = await conn.QueryAsync<ProductRow>(new CommandDefinition(@"
            SELECT Id, Name, CategoryId, Price, Quantity, Threshold, IsActive, CreatedAt
            FROM Products
            WHERE CategoryId = @CategoryId
            ORDER BY Name;",
            new { request.CategoryId },
            cancellationToken: cancellationToken));

        return rows.Select(row => row.ToResult()).ToList();
    }
}