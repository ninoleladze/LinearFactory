using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Employees.Queries.GetEmployeeById;

public record GetEmployeeByIdQuery(int Id) : IRequest<EmployeeDto>;
