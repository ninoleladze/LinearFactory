using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Maintenance.Commands.CreateMaintenanceRecord;

public record CreateMaintenanceRecordCommand(
    int MachineId,
    int PerformedById,
    string Type,
    string Description,
    decimal Cost,
    double DowntimeHours,
    DateTime PerformedDate
) : IRequest<MaintenanceRecordDto>;
