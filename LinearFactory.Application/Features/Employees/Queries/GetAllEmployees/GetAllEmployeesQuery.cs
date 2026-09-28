using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Employees.Queries.GetAllEmployees;

public record GetAllEmployeesQuery : IRequest<List<EmployeeDto>>;
