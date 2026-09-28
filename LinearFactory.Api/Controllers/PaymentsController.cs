using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LinearFactory.Application.Features.Payments.Commands.RecordPayment;
using LinearFactory.Application.Features.Payments.Commands.RefundPayment;
using LinearFactory.Application.Features.Payments.Queries.GetPaymentsByInvoice;
using LinearFactory.Application.Features.Payments.Queries.GetPaymentHistory;

namespace LinearFactory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;
    public PaymentsController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> Record([FromBody] RecordPaymentCommand command)
    {
        var result = await _mediator.Send(command);
        return Created(string.Empty, result);
    }

    [HttpPost("refund")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Refund([FromBody] RefundPaymentCommand command)
    {
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpGet("by-invoice/{invoiceId:int}")]
    public async Task<IActionResult> GetByInvoice(int invoiceId) =>
        Ok(await _mediator.Send(new GetPaymentsByInvoiceQuery(invoiceId)));

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory([FromQuery] DateTime from, [FromQuery] DateTime to) =>
        Ok(await _mediator.Send(new GetPaymentHistoryQuery(from, to)));
}
