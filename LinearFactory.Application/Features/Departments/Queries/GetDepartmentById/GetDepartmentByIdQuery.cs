using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Departments.Queries.GetDepartmentById;

public record GetDepartmentByIdQuery(int Id) : IRequest<DepartmentDto>;
