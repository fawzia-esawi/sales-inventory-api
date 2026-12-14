namespace SalesInventory.Api.Features.Products;

public record ProductResult(
    long Id,
    string Name,
    long CategoryId,
    decimal Price,
    int Quantity,
    int Threshold,
    bool IsActive,
    DateTime CreatedAt);

internal class ProductRow
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public long CategoryId { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int Threshold { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    public ProductResult ToResult() => new(
        Id,
        Name,
        CategoryId,
        Price,
        Quantity,
        Threshold,
        IsActive,
        DateTime.SpecifyKind(CreatedAt, DateTimeKind.Utc));
}