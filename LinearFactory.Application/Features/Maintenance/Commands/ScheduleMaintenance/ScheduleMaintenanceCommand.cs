using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Maintenance.Commands.ScheduleMaintenance;

public record ScheduleMaintenanceCommand(
    int MachineId,
    DateTime NextServiceDate,
    int IntervalDays
) : IRequest<MaintenanceScheduleDto>;
