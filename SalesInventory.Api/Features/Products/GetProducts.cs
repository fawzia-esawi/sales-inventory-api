using Dapper;
using FluentValidation;
using MediatR;
using SalesInventory.Api.Database;
using SalesInventory.Api.Exceptions;

namespace SalesInventory.Api.Features.Products;

public record GetProductsQuery(long? CategoryId, string? Search, bool IncludeInactive)
    : IRequest<IReadOnlyList<ProductResult>>;

public class GetProductsValidator : AbstractValidator<GetProductsQuery>
{
    public GetProductsValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).When(x => x.CategoryId.HasValue)
            .WithMessage("categoryId must be greater than zero.");

        RuleFor(x => x.Search)
            .MaximumLength(100).WithMessage("search must not exceed 100 characters.");

        RuleFor(x => x)
            .Must(x => x.CategoryId.HasValue || !string.IsNullOrWhiteSpace(x.Search))
            .WithMessage("categoryId or search is required.");
    }
}

public class GetProductsHandler : IRequestHandler<GetProductsQuery, IReadOnlyList<ProductResult>>
{
    private readonly IDbConnectionFactory _factory;

    public GetProductsHandler(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<IReadOnlyList<ProductResult>> Handle(
        GetProductsQuery request,
        CancellationToken cancellationToken)
    {
        await using var conn = await _factory.CreateConnectionAsync(cancellationToken);

        if (request.CategoryId.HasValue)
        {
            var categoryExists = await conn.ExecuteScalarAsync<long>(new CommandDefinition(
                "SELECT COUNT(*) FROM Categories WHERE Id = @CategoryId;",
                new { CategoryId = request.CategoryId.Value },
                cancellationToken: cancellationToken));

            if (categoryExists == 0)
                throw new NotFoundException("Category not found.");
        }

        // Only fixed pieces of SQL are joined here; every value goes through a parameter.
        var conditions = new List<string>();
        var parameters = new DynamicParameters();

        if (request.CategoryId.HasValue)
        {
            conditions.Add("CategoryId = @CategoryId");
            parameters.Add("CategoryId", request.CategoryId.Value);
        }

        var search = request.Search?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            conditions.Add("Name LIKE @Pattern ESCAPE '|'");
            parameters.Add("Pattern", $"%{EscapeLike(search)}%");
        }

        if (!request.IncludeInactive)
            conditions.Add("IsActive = 1");

        var where = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : string.Empty;

        var rows = await conn.QueryAsync<ProductRow>(new CommandDefinition($@"
            SELECT Id, Name, CategoryId, Price, Quantity, Threshold, IsActive, CreatedAt
            FROM Products
            {where}
            ORDER BY Name;",
            parameters,
            cancellationToken: cancellationToken));

        return rows.Select(row => row.ToResult()).ToList();
    }

    // Escapes the characters that have a special meaning in LIKE, so the text is matched as written.
    private static string EscapeLike(string value) =>
        value.Replace("|", "||").Replace("%", "|%").Replace("_", "|_");
}