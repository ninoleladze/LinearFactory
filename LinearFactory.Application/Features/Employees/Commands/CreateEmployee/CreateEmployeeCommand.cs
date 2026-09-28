using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Employees.Commands.CreateEmployee;

public record CreateEmployeeCommand(
    string FullName,
    string Email,
    string Phone,
    int DepartmentId,
    string Position,
    DateTime HireDate
) : IRequest<EmployeeDto>;
