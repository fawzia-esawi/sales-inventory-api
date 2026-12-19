using Dapper;
using FluentValidation;
using MediatR;
using SalesInventory.Api.Database;
using SalesInventory.Api.Exceptions;

namespace SalesInventory.Api.Features.Products;

public record IncreaseStockRequest(int Quantity);

public record IncreaseStockCommand(long Id, int Quantity, long CreatedBy) : IRequest<StockIncreaseResult>;

public record StockIncreaseResult(
    long MovementId,
    long ProductId,
    string Name,
    int PreviousQuantity,
    int AddedQuantity,
    int NewQuantity);

public class IncreaseStockValidator : AbstractValidator<IncreaseStockCommand>
{
    public IncreaseStockValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Product id must be greater than zero.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than zero.");
    }
}

internal class StockProductRow
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

public class IncreaseStockHandler : IRequestHandler<IncreaseStockCommand, StockIncreaseResult>
{
    private readonly IDbConnectionFactory _factory;
    private readonly ILogger<IncreaseStockHandler> _logger;

    public IncreaseStockHandler(IDbConnectionFactory factory, ILogger<IncreaseStockHandler> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    public async Task<StockIncreaseResult> Handle(IncreaseStockCommand request, CancellationToken cancellationToken)
    {
        await using var conn = await _factory.CreateConnectionAsync(cancellationToken);
        await using var tx = await conn.BeginTransactionAsync(cancellationToken);

        var product = await conn.QuerySingleOrDefaultAsync<StockProductRow>(new CommandDefinition(
            "SELECT Id, Name, Quantity FROM Products WHERE Id = @Id FOR UPDATE;",
            new { request.Id },
            transaction: tx,
            cancellationToken: cancellationToken));

        if (product is null)
            throw new NotFoundException("Product not found.");

        var newQuantity = (long)product.Quantity + request.Quantity;
        if (newQuantity > int.MaxValue)
            throw new BusinessException("The resulting quantity is too large.");

        await conn.ExecuteAsync(new CommandDefinition(@"
            UPDATE Products
            SET Quantity = Quantity + @Quantity,
                UpdatedAt = UTC_TIMESTAMP(),
                UpdatedBy = @CreatedBy
            WHERE Id = @Id;",
            new { request.Quantity, request.CreatedBy, request.Id },
            transaction: tx,
            cancellationToken: cancellationToken));

        var movementId = await conn.ExecuteScalarAsync<long>(new CommandDefinition(@"
            INSERT INTO StockMovements (ProductId, ChangeQuantity, Reason, CreatedBy)
            VALUES (@ProductId, @ChangeQuantity, @Reason, @CreatedBy);
            SELECT LAST_INSERT_ID();",
            new
            {
                ProductId = request.Id,
                ChangeQuantity = request.Quantity,
                Reason = StockMovementReasons.Restock,
                request.CreatedBy
            },
            transaction: tx,
            cancellationToken: cancellationToken));

        await tx.CommitAsync(cancellationToken);

        _logger.LogInformation(
            "Stock increased for product {ProductId}: +{Quantity}",
            request.Id,
            request.Quantity);

        return new StockIncreaseResult(
            movementId,
            product.Id,
            product.Name,
            product.Quantity,
            request.Quantity,
            (int)newQuantity);
    }
}