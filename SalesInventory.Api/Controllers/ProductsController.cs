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
}