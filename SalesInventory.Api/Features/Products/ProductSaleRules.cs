using SalesInventory.Api.Exceptions;

namespace SalesInventory.Api.Features.Products;

public static class ProductSaleRules
{
    public static void EnsureCanBeSold(string productName, bool isActive)
    {
        if (!isActive)
            throw new BusinessException($"{productName} is inactive and cannot be sold.");
    }
}