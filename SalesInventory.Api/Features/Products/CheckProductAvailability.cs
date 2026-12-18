using Dapper;
using FluentValidation;
using MediatR;
using SalesInventory.Api.Database;
using SalesInventory.Api.Exceptions;

namespace SalesInventory.Api.Features.Products;

public record CheckProductAvailabilityQuery(long Id, int Quantity) : IRequest<ProductAvailabilityResult>;

public record ProductAvailabilityResult(
    long ProductId,
    string Name,
    decimal UnitPrice,
    decimal TotalPrice,
    int RequestedQuantity,
    int AvailableQuantity);

public class CheckProductAvailabilityValidator : AbstractValidator<CheckProductAvailabilityQuery>
{
    public CheckProductAvailabilityValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Product id must be greater than zero.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than zero.");
    }
}

internal class AvailabilityRow
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public bool IsActive { get; set; }
}

public class CheckProductAvailabilityHandler
    : IRequestHandler<CheckProductAvailabilityQuery, ProductAvailabilityResult>
{
    private readonly IDbConnectionFactory _factory;

    public CheckProductAvailabilityHandler(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<ProductAvailabilityResult> Handle(
        CheckProductAvailabilityQuery request,
        CancellationToken cancellationToken)
    {
        await using var conn = await _factory.CreateConnectionAsync(cancellationToken);

        var row = await conn.QuerySingleOrDefaultAsync<AvailabilityRow>(new CommandDefinition(@"
            SELECT Id, Name, Price, Quantity, IsActive
            FROM Products
            WHERE Id = @Id;",
            new { request.Id },
            cancellationToken: cancellationToken));

        if (row is null)
            throw new NotFoundException("Product not found.");

        ProductSaleRules.EnsureCanBeSold(row.Name, row.IsActive);
        ProductSaleRules.EnsureStockAvailable(row.Name, row.Quantity, request.Quantity);

        return new ProductAvailabilityResult(
            row.Id,
            row.Name,
            row.Price,
            row.Price * request.Quantity,
            request.Quantity,
            row.Quantity);
    }
}