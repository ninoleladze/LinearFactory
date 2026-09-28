using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LinearFactory.Application.Features.Employees.Commands.CreateEmployee;
using LinearFactory.Application.Features.Employees.Commands.UpdateEmployee;
using LinearFactory.Application.Features.Employees.Commands.DeleteEmployee;
using LinearFactory.Application.Features.Employees.Commands.AssignCertification;
using LinearFactory.Application.Features.Employees.Queries.GetAllEmployees;
using LinearFactory.Application.Features.Employees.Queries.GetEmployeeById;
using LinearFactory.Application.Features.Employees.Queries.GetEmployeeCertifications;
using LinearFactory.Application.Features.Employees.Queries.GetEmployeesByDepartment;

namespace LinearFactory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IMediator _mediator;
    public EmployeesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _mediator.Send(new GetAllEmployeesQuery()));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Ok(await _mediator.Send(new GetEmployeeByIdQuery(id)));

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeCommand command)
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
        await _mediator.Send(new DeleteEmployeeCommand(id));
        return NoContent();
    }

    [HttpGet("{id:int}/certifications")]
    public async Task<IActionResult> GetCertifications(int id) =>
        Ok(await _mediator.Send(new GetEmployeeCertificationsQuery(id)));

    [HttpPost("{id:int}/assign-certification")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> AssignCertification(int id, [FromBody] AssignCertificationCommand command)
    {
        if (command.EmployeeId != id)
            return BadRequest("Route id does not match command EmployeeId.");
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpGet("by-department/{departmentId:int}")]
    public async Task<IActionResult> GetByDepartment(int departmentId) =>
        Ok(await _mediator.Send(new GetEmployeesByDepartmentQuery(departmentId)));
}
