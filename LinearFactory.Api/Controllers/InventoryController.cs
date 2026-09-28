using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LinearFactory.Application.Features.Inventory.Commands.CreateInventoryItem;
using LinearFactory.Application.Features.Inventory.Commands.UpdateInventoryItem;
using LinearFactory.Application.Features.Inventory.Commands.DeleteInventoryItem;
using LinearFactory.Application.Features.Inventory.Commands.AdjustQuantity;
using LinearFactory.Application.Features.Inventory.Commands.TransferStock;
using LinearFactory.Application.Features.Inventory.Queries.GetAllInventory;
using LinearFactory.Application.Features.Inventory.Queries.GetLowStockItems;
using LinearFactory.Application.Features.Inventory.Queries.GetInventoryByWarehouse;

namespace LinearFactory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InventoryController : ControllerBase
{
    private readonly IMediator _mediator;
    public InventoryController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _mediator.Send(new GetAllInventoryQuery()));

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create([FromBody] CreateInventoryItemCommand command)
    {
        var result = await _mediator.Send(command);
        return Created(string.Empty, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateInventoryItemCommand command)
    {
        if (command.Id != id)
            return BadRequest("Route id does not match command id.");
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _mediator.Send(new DeleteInventoryItemCommand(id));
        return NoContent();
    }

    [HttpPatch("adjust")]
    [Authorize(Roles = "Admin,Manager,Operator")]
    public async Task<IActionResult> Adjust([FromBody] AdjustQuantityCommand command)
    {
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpPost("transfer")]
    [Authorize(Roles = "Admin,Manager,Operator")]
    public async Task<IActionResult> Transfer([FromBody] TransferStockCommand command)
    {
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock() =>
        Ok(await _mediator.Send(new GetLowStockItemsQuery()));

    [HttpGet("by-warehouse/{warehouseId:int}")]
    public async Task<IActionResult> GetByWarehouse(int warehouseId) =>
        Ok(await _mediator.Send(new GetInventoryByWarehouseQuery(warehouseId)));
}
