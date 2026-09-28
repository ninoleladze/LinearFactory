using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LinearFactory.Application.Features.Sales.Commands.CreateSalesOrder;
using LinearFactory.Application.Features.Sales.Commands.UpdateSalesOrder;
using LinearFactory.Application.Features.Sales.Commands.CancelSalesOrder;
using LinearFactory.Application.Features.Sales.Commands.ConfirmSalesOrder;
using LinearFactory.Application.Features.Sales.Commands.AddOrderItem;
using LinearFactory.Application.Features.Sales.Commands.RemoveOrderItem;
using LinearFactory.Application.Features.Sales.Commands.UpdateOrderItemQuantity;
using LinearFactory.Application.Features.Sales.Queries.GetAllSalesOrders;
using LinearFactory.Application.Features.Sales.Queries.GetSalesOrderById;
using LinearFactory.Application.Features.Sales.Queries.GetOrdersByCustomer;
using LinearFactory.Application.Features.Sales.Queries.GetOrdersByStatus;
using LinearFactory.Application.Features.Sales.Queries.GetSalesReport;
using LinearFactory.Domain.Enums;

namespace LinearFactory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SalesOrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    public SalesOrdersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> GetAll() =>
        Ok(await _mediator.Send(new GetAllSalesOrdersQuery()));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Ok(await _mediator.Send(new GetSalesOrderByIdQuery(id)));

    [HttpPost]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> Create([FromBody] CreateSalesOrderCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSalesOrderCommand command)
    {
        if (command.Id != id)
            return BadRequest("Route id does not match command id.");
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> Cancel(int id)
    {
        await _mediator.Send(new CancelSalesOrderCommand(id));
        return NoContent();
    }

    [HttpPost("{id:int}/confirm")]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> Confirm(int id)
    {
        await _mediator.Send(new ConfirmSalesOrderCommand(id));
        return NoContent();
    }

    [HttpPost("{id:int}/items")]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> AddItem(int id, [FromBody] AddOrderItemCommand command)
    {
        if (command.SalesOrderId != id)
            return BadRequest("Route id does not match command SalesOrderId.");
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id:int}/items/{itemId:int}")]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> RemoveItem(int id, int itemId)
    {
        await _mediator.Send(new RemoveOrderItemCommand(id, itemId));
        return NoContent();
    }

    [HttpPatch("{id:int}/items/{itemId:int}/quantity")]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> UpdateItemQuantity(int id, int itemId, [FromBody] int quantity)
    {
        await _mediator.Send(new UpdateOrderItemQuantityCommand(id, itemId, quantity));
        return NoContent();
    }

    [HttpGet("by-customer/{customerId:int}")]
    public async Task<IActionResult> GetByCustomer(int customerId) =>
        Ok(await _mediator.Send(new GetOrdersByCustomerQuery(customerId)));

    [HttpGet("by-status/{status}")]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> GetByStatus(SalesOrderStatus status) =>
        Ok(await _mediator.Send(new GetSalesOrdersByStatusQuery(status)));

    [HttpGet("report")]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> GetReport([FromQuery] string period = "monthly") =>
        Ok(await _mediator.Send(new GetSalesReportQuery(period)));
}
