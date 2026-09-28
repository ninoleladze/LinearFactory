using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LinearFactory.Application.Features.ProductionOrders.Commands.CreateProductionOrder;
using LinearFactory.Application.Features.ProductionOrders.Commands.UpdateProductionOrder;
using LinearFactory.Application.Features.ProductionOrders.Commands.DeleteProductionOrder;
using LinearFactory.Application.Features.ProductionOrders.Commands.UpdateOrderStatus;
using LinearFactory.Application.Features.ProductionOrders.Queries.GetAllOrders;
using LinearFactory.Application.Features.ProductionOrders.Queries.GetOrderById;
using LinearFactory.Application.Features.ProductionOrders.Queries.GetOrdersByStatus;
using LinearFactory.Domain.Enums;

namespace LinearFactory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductionOrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    public ProductionOrdersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _mediator.Send(new GetAllOrdersQuery()));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Ok(await _mediator.Send(new GetOrderByIdQuery(id)));

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create([FromBody] CreateProductionOrderCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductionOrderCommand command)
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
        await _mediator.Send(new DeleteProductionOrderCommand(id));
        return NoContent();
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Admin,Manager,Operator")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] OrderStatus status)
    {
        await _mediator.Send(new UpdateOrderStatusCommand(id, status));
        return NoContent();
    }

    [HttpGet("by-status/{status}")]
    public async Task<IActionResult> GetByStatus(OrderStatus status) =>
        Ok(await _mediator.Send(new GetOrdersByStatusQuery(status)));
}
