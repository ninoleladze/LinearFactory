using LinearFactory.Application.Exceptions;
using LinearFactory.Domain.Enums;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Maintenance.Commands.CompleteMaintenance;

public class CompleteMaintenanceCommandHandler : IRequestHandler<CompleteMaintenanceCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public CompleteMaintenanceCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(CompleteMaintenanceCommand request, CancellationToken cancellationToken)
    {
        var record = await _context.MaintenanceRecords.FindAsync(new object[] { request.MaintenanceRecordId }, cancellationToken)
            ?? throw new NotFoundException("MaintenanceRecord", request.MaintenanceRecordId);

        var machine = await _context.Machines.FindAsync(new object[] { record.MachineId }, cancellationToken)
            ?? throw new NotFoundException("Machine", record.MachineId);

        machine.Status = MachineStatus.Idle;
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
