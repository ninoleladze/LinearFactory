using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LinearFactory.Application.Features.Dashboard.Queries.GetProductionOverview;
using LinearFactory.Application.Features.Dashboard.Queries.GetMachineStatusSummary;
using LinearFactory.Application.Features.Dashboard.Queries.GetInventoryAlerts;
using LinearFactory.Application.Features.Dashboard.Queries.GetSalesSummary;
using LinearFactory.Application.Features.Dashboard.Queries.GetRevenueReport;

namespace LinearFactory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IMediator _mediator;
    public DashboardController(IMediator mediator) => _mediator = mediator;

    [HttpGet("production-overview")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetProductionOverview() =>
        Ok(await _mediator.Send(new GetProductionOverviewQuery()));

    [HttpGet("machine-status")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetMachineStatus() =>
        Ok(await _mediator.Send(new GetMachineStatusSummaryQuery()));

    [HttpGet("inventory-alerts")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetInventoryAlerts() =>
        Ok(await _mediator.Send(new GetInventoryAlertsQuery()));

    [HttpGet("sales-summary")]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> GetSalesSummary() =>
        Ok(await _mediator.Send(new GetSalesSummaryQuery()));

    [HttpGet("revenue-report")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetRevenueReport([FromQuery] string period = "monthly") =>
        Ok(await _mediator.Send(new GetRevenueReportQuery(period)));
}
