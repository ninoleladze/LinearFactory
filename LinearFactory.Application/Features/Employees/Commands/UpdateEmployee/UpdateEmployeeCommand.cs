using MediatR;

namespace LinearFactory.Application.Features.Employees.Commands.UpdateEmployee;

public record UpdateEmployeeCommand(
    int Id,
    string FullName,
    string Email,
    string Phone,
    int DepartmentId,
    string Position,
    DateTime HireDate,
    bool IsActive
) : IRequest<Unit>;
