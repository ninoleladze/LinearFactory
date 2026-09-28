using MediatR;

namespace LinearFactory.Application.Features.Departments.Commands.UpdateDepartment;

public record UpdateDepartmentCommand(int Id, string Name, int? ManagerId, string Location, decimal Budget) : IRequest<Unit>;
