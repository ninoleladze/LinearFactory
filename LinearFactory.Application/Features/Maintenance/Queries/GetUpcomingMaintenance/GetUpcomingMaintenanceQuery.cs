using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Maintenance.Queries.GetUpcomingMaintenance;

public record GetUpcomingMaintenanceQuery(int WithinDays) : IRequest<List<MaintenanceScheduleDto>>;
