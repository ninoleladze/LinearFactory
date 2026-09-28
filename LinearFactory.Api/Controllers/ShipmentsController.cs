using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LinearFactory.Application.Features.Shipments.Commands.CreateShipment;
using LinearFactory.Application.Features.Shipments.Commands.UpdateShipmentStatus;
using LinearFactory.Application.Features.Shipments.Commands.MarkAsDelivered;
using LinearFactory.Application.Features.Shipments.Queries.GetActiveShipments;
using LinearFactory.Application.Features.Shipments.Queries.GetShipmentsByOrder;
using LinearFactory.Domain.Enums;

namespace LinearFactory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ShipmentsController : ControllerBase
{
    private readonly IMediator _mediator;
    public ShipmentsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [Authorize(Roles = "Admin,Manager,SalesManager,Operator")]
    public async Task<IActionResult> GetActive() =>
        Ok(await _mediator.Send(new GetActiveShipmentsQuery()));

    [HttpPost]
    [Authorize(Roles = "Admin,Manager,Operator")]
    public async Task<IActionResult> Create([FromBody] CreateShipmentCommand command)
    {
        var result = await _mediator.Send(command);
        return Created(string.Empty, result);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Admin,Manager,Operator")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] ShipmentStatus status)
    {
        await _mediator.Send(new UpdateShipmentStatusCommand(id, status));
        return NoContent();
    }

    [HttpPatch("{id:int}/deliver")]
    [Authorize(Roles = "Admin,Manager,Operator")]
    public async Task<IActionResult> MarkDelivered(int id)
    {
        await _mediator.Send(new MarkAsDeliveredCommand(id));
        return NoContent();
    }

    [HttpGet("by-order/{orderId:int}")]
    [Authorize(Roles = "Admin,Manager,SalesManager,Operator")]
    public async Task<IActionResult> GetByOrder(int orderId) =>
        Ok(await _mediator.Send(new GetShipmentsByOrderQuery(orderId)));
}
