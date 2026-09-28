using MediatR;

namespace LinearFactory.Application.Features.Employees.Commands.DeleteEmployee;

public record DeleteEmployeeCommand(int Id) : IRequest<Unit>;
