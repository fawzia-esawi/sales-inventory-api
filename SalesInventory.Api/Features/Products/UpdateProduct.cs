using Dapper;
using FluentValidation;
using MediatR;
using MySqlConnector;
using SalesInventory.Api.Database;
using SalesInventory.Api.Exceptions;

namespace SalesInventory.Api.Features.Products;

// The quantity is not part of the request: it changes only through stock adjustments.
public record UpdateProductRequest(string Name, long CategoryId, decimal Price, int Threshold);

public record UpdateProductCommand(
    long Id,
    string Name,
    long CategoryId,
    decimal Price,
    int Threshold,
    long UpdatedBy) : IRequest<ProductResult>;

public class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Product id must be greater than zero.");

        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Name is required.")
            .Must(name => name.Trim().Length >= 2).WithMessage("Name must be at least 2 characters.")
            .Must(name => name.Trim().Length <= 150).WithMessage("Name must not exceed 150 characters.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Category is required.");

        RuleFor(x => x.Price)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("Price must be greater than zero.")
            .PrecisionScale(18, 2, true).WithMessage("Price must have at most 2 decimal places.");

        RuleFor(x => x.Threshold)
            .GreaterThanOrEqualTo(0).WithMessage("Threshold must not be negative.");
    }
}

internal class ExistingProductRow
{
    public long Id { get; set; }
    public long CategoryId { get; set; }
}

public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, ProductResult>
{
    private const string DuplicateMessage = "A product with this name already exists in this category.";

    private readonly IDbConnectionFactory _factory;
    private readonly ILogger<UpdateProductHandler> _logger;

    public UpdateProductHandler(IDbConnectionFactory factory, ILogger<UpdateProductHandler> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    public async Task<ProductResult> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        await using var conn = await _factory.CreateConnectionAsync(cancellationToken);

        var existing = await conn.QuerySingleOrDefaultAsync<ExistingProductRow>(new CommandDefinition(
            "SELECT Id, CategoryId FROM Products WHERE Id = @Id;",
            new { request.Id },
            cancellationToken: cancellationToken));

        if (existing is null)
            throw new NotFoundException("Product not found.");

        var category = await conn.QuerySingleOrDefaultAsync<CategoryStatusRow>(new CommandDefinition(
            "SELECT Id, IsActive FROM Categories WHERE Id = @CategoryId;",
            new { request.CategoryId },
            cancellationToken: cancellationToken));

        if (category is null)
            throw new NotFoundException("Category not found.");

        // A product can stay in a category that was deactivated later, but cannot be moved into one.
        if (category.Id != existing.CategoryId && !category.IsActive)
            throw new BusinessException("Category is inactive. Choose an active category.");

        var duplicates = await conn.ExecuteScalarAsync<long>(new CommandDefinition(@"
            SELECT COUNT(*) FROM Products
            WHERE CategoryId = @CategoryId AND Name = @Name AND Id <> @Id;",
            new { request.CategoryId, Name = name, request.Id },
            cancellationToken: cancellationToken));

        if (duplicates > 0)
            throw new DuplicateResourceException(DuplicateMessage);

        try
        {
            await conn.ExecuteAsync(new CommandDefinition(@"
                UPDATE Products
                SET Name = @Name,
                    CategoryId = @CategoryId,
                    Price = @Price,
                    Threshold = @Threshold,
                    UpdatedAt = UTC_TIMESTAMP(),
                    UpdatedBy = @UpdatedBy
                WHERE Id = @Id;",
                new
                {
                    Name = name,
                    request.CategoryId,
                    request.Price,
                    request.Threshold,
                    request.UpdatedBy,
                    request.Id
                },
                cancellationToken: cancellationToken));
        }
        catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
        {
            // Two requests with the same name at the same moment: the unique index decides.
            throw new DuplicateResourceException(DuplicateMessage);
        }

        var row = await conn.QuerySingleAsync<ProductRow>(new CommandDefinition(@"
            SELECT Id, Name, CategoryId, Price, Quantity, Threshold, IsActive, CreatedAt
            FROM Products
            WHERE Id = @Id;",
            new { request.Id },
            cancellationToken: cancellationToken));

        _logger.LogInformation("Product updated: {ProductId}", request.Id);

        return row.ToResult();
    }
}