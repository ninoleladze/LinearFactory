using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Employees.Queries.GetEmployeesByDepartment;

public record GetEmployeesByDepartmentQuery(int DepartmentId) : IRequest<List<EmployeeDto>>;
