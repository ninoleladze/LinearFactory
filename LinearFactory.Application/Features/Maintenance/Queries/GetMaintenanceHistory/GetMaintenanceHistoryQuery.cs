using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Maintenance.Queries.GetMaintenanceHistory;

public record GetMaintenanceHistoryQuery(int MachineId) : IRequest<List<MaintenanceRecordDto>>;
