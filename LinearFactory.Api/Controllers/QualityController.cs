using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LinearFactory.Application.Features.QualityControl.Commands.CreateInspection;
using LinearFactory.Application.Features.QualityControl.Commands.SubmitInspectionResult;
using LinearFactory.Application.Features.QualityControl.Commands.CreateDefectReport;
using LinearFactory.Application.Features.QualityControl.Queries.GetDefectReports;
using LinearFactory.Application.Features.QualityControl.Queries.GetInspectionsByOrder;
using LinearFactory.Application.Features.QualityControl.Queries.GetQualityMetrics;
using LinearFactory.Domain.Enums;

namespace LinearFactory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class QualityController : ControllerBase
{
    private readonly IMediator _mediator;
    public QualityController(IMediator mediator) => _mediator = mediator;

    [HttpPost("inspections")]
    [Authorize(Roles = "Admin,Inspector")]
    public async Task<IActionResult> CreateInspection([FromBody] CreateInspectionCommand command)
    {
        var result = await _mediator.Send(command);
        return Created(string.Empty, result);
    }

    [HttpPost("inspections/{id:int}/result")]
    [Authorize(Roles = "Admin,Inspector")]
    public async Task<IActionResult> SubmitResult(int id, [FromBody] SubmitInspectionResultCommand command)
    {
        if (command.InspectionId != id)
            return BadRequest("Route id does not match command InspectionId.");
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpPost("defect-reports")]
    [Authorize(Roles = "Admin,Inspector")]
    public async Task<IActionResult> CreateDefectReport([FromBody] CreateDefectReportCommand command)
    {
        var result = await _mediator.Send(command);
        return Created(string.Empty, result);
    }

    [HttpGet("inspections/by-order/{orderId:int}")]
    public async Task<IActionResult> GetInspectionsByOrder(int orderId) =>
        Ok(await _mediator.Send(new GetInspectionsByOrderQuery(orderId)));

    [HttpGet("defect-reports")]
    public async Task<IActionResult> GetDefectReports([FromQuery] DefectSeverity? severity) =>
        Ok(await _mediator.Send(new GetDefectReportsQuery(severity)));

    [HttpGet("metrics")]
    public async Task<IActionResult> GetMetrics() =>
        Ok(await _mediator.Send(new GetQualityMetricsQuery()));
}
