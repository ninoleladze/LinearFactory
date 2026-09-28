using MediatR;

namespace LinearFactory.Application.Features.Maintenance.Commands.CompleteMaintenance;

public record CompleteMaintenanceCommand(int MaintenanceRecordId) : IRequest<Unit>;
