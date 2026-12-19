using Dapper;
using FluentValidation;
using MediatR;
using SalesInventory.Api.Database;
using SalesInventory.Api.Exceptions;

namespace SalesInventory.Api.Features.Products;

public record UpdateProductStatusRequest(bool? IsActive);

public record UpdateProductStatusCommand(long Id, bool? IsActive, long UpdatedBy) : IRequest<ProductResult>;

public class UpdateProductStatusValidator : AbstractValidator<UpdateProductStatusCommand>
{
    public UpdateProductStatusValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Product id must be greater than zero.");

        RuleFor(x => x.IsActive)
            .NotNull().WithMessage("isActive is required.");
    }
}

public class UpdateProductStatusHandler : IRequestHandler<UpdateProductStatusCommand, ProductResult>
{
    private readonly IDbConnectionFactory _factory;
    private readonly ILogger<UpdateProductStatusHandler> _logger;

    public UpdateProductStatusHandler(IDbConnectionFactory factory, ILogger<UpdateProductStatusHandler> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    public async Task<ProductResult> Handle(UpdateProductStatusCommand request, CancellationToken cancellationToken)
    {
        var isActive = request.IsActive!.Value;

        await using var conn = await _factory.CreateConnectionAsync(cancellationToken);

        var row = await conn.QuerySingleOrDefaultAsync<ProductRow>(new CommandDefinition(@"
            SELECT Id, Name, CategoryId, Price, Quantity, Threshold, IsActive, CreatedAt
            FROM Products
            WHERE Id = @Id;",
            new { request.Id },
            cancellationToken: cancellationToken));

        if (row is null)
            throw new NotFoundException("Product not found.");

        if (row.IsActive == isActive)
            return row.ToResult();

        await conn.ExecuteAsync(new CommandDefinition(@"
            UPDATE Products
            SET IsActive = @IsActive,
                UpdatedAt = UTC_TIMESTAMP(),
                UpdatedBy = @UpdatedBy
            WHERE Id = @Id;",
            new { IsActive = isActive, request.UpdatedBy, request.Id },
            cancellationToken: cancellationToken));

        row.IsActive = isActive;

        _logger.LogInformation("Product {ProductId} status changed to active={IsActive}", request.Id, isActive);

        return row.ToResult();
    }
}