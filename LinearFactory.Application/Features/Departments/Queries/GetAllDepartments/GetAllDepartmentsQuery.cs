using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Departments.Queries.GetAllDepartments;

public record GetAllDepartmentsQuery : IRequest<List<DepartmentDto>>;
