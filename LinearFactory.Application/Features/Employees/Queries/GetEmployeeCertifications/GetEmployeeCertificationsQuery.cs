using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Employees.Queries.GetEmployeeCertifications;

public record GetEmployeeCertificationsQuery(int EmployeeId) : IRequest<List<EmployeeCertificationDto>>;
