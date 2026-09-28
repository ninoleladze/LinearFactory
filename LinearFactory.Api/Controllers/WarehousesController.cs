using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LinearFactory.Application.Features.Warehouses.Commands.CreateWarehouse;
using LinearFactory.Application.Features.Warehouses.Commands.UpdateWarehouse;
using LinearFactory.Application.Features.Warehouses.Commands.DeleteWarehouse;
using LinearFactory.Application.Features.Warehouses.Queries.GetAllWarehouses;
using LinearFactory.Application.Features.Warehouses.Queries.GetWarehouseById;
using LinearFactory.Application.Features.Warehouses.Queries.GetWarehouseInventory;

namespace LinearFactory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WarehousesController : ControllerBase
{
    private readonly IMediator _mediator;
    public WarehousesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _mediator.Send(new GetAllWarehousesQuery()));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Ok(await _mediator.Send(new GetWarehouseByIdQuery(id)));

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create([FromBody] CreateWarehouseCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateWarehouseCommand command)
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
        await _mediator.Send(new DeleteWarehouseCommand(id));
        return NoContent();
    }

    [HttpGet("{id:int}/inventory")]
    public async Task<IActionResult> GetInventory(int id) =>
        Ok(await _mediator.Send(new GetWarehouseInventoryQuery(id)));
}
