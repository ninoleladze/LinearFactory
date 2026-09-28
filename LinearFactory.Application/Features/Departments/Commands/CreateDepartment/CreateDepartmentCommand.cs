using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Departments.Commands.CreateDepartment;

public record CreateDepartmentCommand(string Name, int? ManagerId, string Location, decimal Budget) : IRequest<DepartmentDto>;
