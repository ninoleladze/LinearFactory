using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LinearFactory.Application.Features.Maintenance.Commands.CreateMaintenanceRecord;
using LinearFactory.Application.Features.Maintenance.Commands.ScheduleMaintenance;
using LinearFactory.Application.Features.Maintenance.Commands.CompleteMaintenance;
using LinearFactory.Application.Features.Maintenance.Queries.GetMaintenanceHistory;
using LinearFactory.Application.Features.Maintenance.Queries.GetUpcomingMaintenance;

namespace LinearFactory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MaintenanceController : ControllerBase
{
    private readonly IMediator _mediator;
    public MaintenanceController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    [Authorize(Roles = "Admin,Manager,Operator")]
    public async Task<IActionResult> Create([FromBody] CreateMaintenanceRecordCommand command)
    {
        var result = await _mediator.Send(command);
        return Created(string.Empty, result);
    }

    [HttpPost("schedule")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Schedule([FromBody] ScheduleMaintenanceCommand command)
    {
        var result = await _mediator.Send(command);
        return Created(string.Empty, result);
    }

    [HttpPost("{id:int}/complete")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Complete(int id)
    {
        await _mediator.Send(new CompleteMaintenanceCommand(id));
        return NoContent();
    }

    [HttpGet("by-machine/{machineId:int}")]
    public async Task<IActionResult> GetByMachine(int machineId) =>
        Ok(await _mediator.Send(new GetMaintenanceHistoryQuery(machineId)));

    [HttpGet("upcoming")]
    public async Task<IActionResult> GetUpcoming([FromQuery] int withinDays = 30) =>
        Ok(await _mediator.Send(new GetUpcomingMaintenanceQuery(withinDays)));
}
