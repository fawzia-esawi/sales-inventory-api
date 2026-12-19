using MediatR;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Api.Authorization;
using SalesInventory.Api.Common;
using SalesInventory.Api.Features.Products;

namespace SalesInventory.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [HasPermission(PermissionCodes.CashierAccess, PermissionCodes.InventoryAccess)]
    public async Task<ActionResult<IReadOnlyList<ProductResult>>> Get(
        [FromQuery] long? categoryId,
        [FromQuery] string? search,
        [FromQuery] bool includeInactive,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetProductsQuery(categoryId, search, includeInactive), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id}/availability")]
    [HasPermission(PermissionCodes.CashierAccess)]
    public async Task<ActionResult<ProductAvailabilityResult>> CheckAvailability(
        long id,
        [FromQuery] int quantity = 1,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new CheckProductAvailabilityQuery(id, quantity), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [HasPermission(PermissionCodes.ProductCreate)]
    public async Task<ActionResult<ProductResult>> Create(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateProductCommand(
            request.Name,
            request.CategoryId,
            request.Price,
            request.Quantity,
            request.Threshold,
            User.GetUserId());

        var result = await _mediator.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPost("{id}/stock")]
    [HasPermission(PermissionCodes.StockAdjust)]
    public async Task<ActionResult<StockIncreaseResult>> IncreaseStock(
        long id,
        [FromBody] IncreaseStockRequest request,
        CancellationToken cancellationToken)
    {
        var command = new IncreaseStockCommand(id, request.Quantity, User.GetUserId());

        var result = await _mediator.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPut("{id}")]
    [HasPermission(PermissionCodes.ProductEdit)]
    public async Task<ActionResult<ProductResult>> Update(
        long id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProductCommand(
            id,
            request.Name,
            request.CategoryId,
            request.Price,
            request.Threshold,
            User.GetUserId());

        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpPatch("{id}/status")]
    [HasPermission(PermissionCodes.ProductToggleActive)]
    public async Task<ActionResult<ProductResult>> UpdateStatus(
        long id,
        [FromBody] UpdateProductStatusRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProductStatusCommand(id, request.IsActive, User.GetUserId());

        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }
}