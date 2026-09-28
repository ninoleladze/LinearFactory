using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LinearFactory.Application.Features.Invoices.Commands.GenerateInvoice;
using LinearFactory.Application.Features.Invoices.Commands.SendInvoice;
using LinearFactory.Application.Features.Invoices.Commands.MarkAsPaid;
using LinearFactory.Application.Features.Invoices.Commands.CancelInvoice;
using LinearFactory.Application.Features.Invoices.Queries.GetAllInvoices;
using LinearFactory.Application.Features.Invoices.Queries.GetInvoiceById;
using LinearFactory.Application.Features.Invoices.Queries.GetInvoicesByCustomer;
using LinearFactory.Application.Features.Invoices.Queries.GetOverdueInvoices;

namespace LinearFactory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InvoicesController : ControllerBase
{
    private readonly IMediator _mediator;
    public InvoicesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> GetAll() =>
        Ok(await _mediator.Send(new GetAllInvoicesQuery()));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Ok(await _mediator.Send(new GetInvoiceByIdQuery(id)));

    [HttpPost("generate")]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> Generate([FromBody] GenerateInvoiceCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPost("{id:int}/send")]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> Send(int id)
    {
        await _mediator.Send(new SendInvoiceCommand(id));
        return NoContent();
    }

    [HttpPatch("{id:int}/mark-paid")]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> MarkPaid(int id, [FromBody] decimal paidAmount)
    {
        await _mediator.Send(new MarkAsPaidCommand(id, paidAmount));
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Cancel(int id)
    {
        await _mediator.Send(new CancelInvoiceCommand(id));
        return NoContent();
    }

    [HttpGet("by-customer/{customerId:int}")]
    public async Task<IActionResult> GetByCustomer(int customerId) =>
        Ok(await _mediator.Send(new GetInvoicesByCustomerQuery(customerId)));

    [HttpGet("overdue")]
    public async Task<IActionResult> GetOverdue() =>
        Ok(await _mediator.Send(new GetOverdueInvoicesQuery()));
}
