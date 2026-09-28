using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LinearFactory.Application.Features.Machines.Commands.CreateMachine;
using LinearFactory.Application.Features.Machines.Commands.UpdateMachine;
using LinearFactory.Application.Features.Machines.Commands.DeleteMachine;
using LinearFactory.Application.Features.Machines.Commands.UpdateMachineStatus;
using LinearFactory.Application.Features.Machines.Queries.GetAllMachines;
using LinearFactory.Application.Features.Machines.Queries.GetMachineById;
using LinearFactory.Application.Features.Machines.Queries.GetMachineTelemetry;
using LinearFactory.Domain.Enums;

namespace LinearFactory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MachinesController : ControllerBase
{
    private readonly IMediator _mediator;
    public MachinesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _mediator.Send(new GetAllMachinesQuery()));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Ok(await _mediator.Send(new GetMachineByIdQuery(id)));

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create([FromBody] CreateMachineCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateMachineCommand command)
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
        await _mediator.Send(new DeleteMachineCommand(id));
        return NoContent();
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Admin,Manager,Operator")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] MachineStatus status)
    {
        await _mediator.Send(new UpdateMachineStatusCommand(id, status));
        return NoContent();
    }

    [HttpGet("{id:int}/telemetry")]
    public async Task<IActionResult> GetTelemetry(int id, [FromQuery] DateTime? from, [FromQuery] DateTime? to) =>
        Ok(await _mediator.Send(new GetMachineTelemetryQuery(id, from, to)));
}
