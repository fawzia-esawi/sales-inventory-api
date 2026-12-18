using SalesInventory.Api.Exceptions;

namespace SalesInventory.Api.Features.Products;

public static class ProductSaleRules
{
    public static void EnsureCanBeSold(string productName, bool isActive)
    {
        if (!isActive)
            throw new BusinessException($"{productName} is inactive and cannot be sold.");
    }

    public static void EnsureStockAvailable(string productName, int availableQuantity, int requestedQuantity)
    {
        if (availableQuantity <= 0)
            throw new BusinessException($"{productName} is out of stock.");

        if (availableQuantity < requestedQuantity)
            throw new BusinessException(
                $"Only {availableQuantity} of {productName} available, {requestedQuantity} requested.");
    }
}