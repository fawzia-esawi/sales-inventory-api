using Dapper;
using FluentValidation;
using MediatR;
using MySqlConnector;
using SalesInventory.Api.Database;
using SalesInventory.Api.Exceptions;

namespace SalesInventory.Api.Features.Products;

public record CreateProductRequest(string Name, long CategoryId, decimal Price, int Quantity, int Threshold);

public record CreateProductCommand(
    string Name,
    long CategoryId,
    decimal Price,
    int Quantity,
    int Threshold,
    long CreatedBy) : IRequest<ProductResult>;

public class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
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

        RuleFor(x => x.Quantity)
            .GreaterThanOrEqualTo(0).WithMessage("Initial quantity must not be negative.");

        RuleFor(x => x.Threshold)
            .GreaterThanOrEqualTo(0).WithMessage("Threshold must not be negative.");
    }
}

internal class CategoryStatusRow
{
    public long Id { get; set; }
    public bool IsActive { get; set; }
}

public class CreateProductHandler : IRequestHandler<CreateProductCommand, ProductResult>
{
    private const string DuplicateMessage = "A product with this name already exists in this category.";

    private readonly IDbConnectionFactory _factory;
    private readonly ILogger<CreateProductHandler> _logger;

    public CreateProductHandler(IDbConnectionFactory factory, ILogger<CreateProductHandler> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    public async Task<ProductResult> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        await using var conn = await _factory.CreateConnectionAsync(cancellationToken);

        var category = await conn.QuerySingleOrDefaultAsync<CategoryStatusRow>(new CommandDefinition(
            "SELECT Id, IsActive FROM Categories WHERE Id = @CategoryId;",
            new { request.CategoryId },
            cancellationToken: cancellationToken));

        if (category is null)
            throw new NotFoundException("Category not found.");

        if (!category.IsActive)
            throw new BusinessException("Category is inactive. Activate it before adding products.");

        var duplicates = await conn.ExecuteScalarAsync<long>(new CommandDefinition(
            "SELECT COUNT(*) FROM Products WHERE CategoryId = @CategoryId AND Name = @Name;",
            new { request.CategoryId, Name = name },
            cancellationToken: cancellationToken));

        if (duplicates > 0)
            throw new DuplicateResourceException(DuplicateMessage);

        long id;
        try
        {
            id = await conn.ExecuteScalarAsync<long>(new CommandDefinition(@"
                INSERT INTO Products (Name, CategoryId, Price, Quantity, Threshold, IsActive, CreatedBy)
                VALUES (@Name, @CategoryId, @Price, @Quantity, @Threshold, 1, @CreatedBy);
                SELECT LAST_INSERT_ID();",
                new
                {
                    Name = name,
                    request.CategoryId,
                    request.Price,
                    request.Quantity,
                    request.Threshold,
                    request.CreatedBy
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
            new { Id = id },
            cancellationToken: cancellationToken));

        _logger.LogInformation("Product created: {ProductId} in category {CategoryId}", id, request.CategoryId);

        return row.ToResult();
    }
}