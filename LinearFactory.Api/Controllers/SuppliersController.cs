using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LinearFactory.Application.Features.Suppliers.Commands.CreateSupplier;
using LinearFactory.Application.Features.Suppliers.Commands.UpdateSupplier;
using LinearFactory.Application.Features.Suppliers.Commands.DeleteSupplier;
using LinearFactory.Application.Features.Suppliers.Commands.CreatePurchaseOrder;
using LinearFactory.Application.Features.Suppliers.Queries.GetAllSuppliers;
using LinearFactory.Application.Features.Suppliers.Queries.GetSupplierById;
using LinearFactory.Application.Features.Suppliers.Queries.GetPurchaseOrders;
using LinearFactory.Domain.Enums;

namespace LinearFactory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SuppliersController : ControllerBase
{
    private readonly IMediator _mediator;
    public SuppliersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _mediator.Send(new GetAllSuppliersQuery()));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Ok(await _mediator.Send(new GetSupplierByIdQuery(id)));

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create([FromBody] CreateSupplierCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSupplierCommand command)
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
        await _mediator.Send(new DeleteSupplierCommand(id));
        return NoContent();
    }

    [HttpGet("{id:int}/purchase-orders")]
    public async Task<IActionResult> GetPurchaseOrders([FromQuery] OrderStatus? status) =>
        Ok(await _mediator.Send(new GetPurchaseOrdersQuery(status)));

    [HttpPost("{id:int}/purchase-orders")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> CreatePurchaseOrder(int id, [FromBody] CreatePurchaseOrderCommand command)
    {
        if (command.SupplierId != id)
            return BadRequest("Route id does not match command SupplierId.");
        var result = await _mediator.Send(command);
        return Created(string.Empty, result);
    }
}
