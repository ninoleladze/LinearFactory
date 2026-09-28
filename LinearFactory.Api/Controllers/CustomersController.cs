using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LinearFactory.Application.Features.Customers.Commands.CreateCustomer;
using LinearFactory.Application.Features.Customers.Commands.UpdateCustomer;
using LinearFactory.Application.Features.Customers.Commands.DeleteCustomer;
using LinearFactory.Application.Features.Customers.Queries.GetAllCustomers;
using LinearFactory.Application.Features.Customers.Queries.GetCustomerById;
using LinearFactory.Application.Features.Customers.Queries.GetCustomerOrderHistory;

namespace LinearFactory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;
    public CustomersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> GetAll() =>
        Ok(await _mediator.Send(new GetAllCustomersQuery()));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Ok(await _mediator.Send(new GetCustomerByIdQuery(id)));

    [HttpPost]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> Create([FromBody] CreateCustomerCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCustomerCommand command)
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
        await _mediator.Send(new DeleteCustomerCommand(id));
        return NoContent();
    }

    [HttpGet("{id:int}/orders")]
    public async Task<IActionResult> GetOrderHistory(int id) =>
        Ok(await _mediator.Send(new GetCustomerOrderHistoryQuery(id)));
}
