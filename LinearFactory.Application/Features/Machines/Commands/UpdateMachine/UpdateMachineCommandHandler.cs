using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Machines.Commands.UpdateMachine;

public class UpdateMachineCommandHandler : IRequestHandler<UpdateMachineCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateMachineCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateMachineCommand request, CancellationToken cancellationToken)
    {
        var machine = await _context.Machines.FindAsync(new object[] { request.Id }, cancellationToken)
            ?? throw new NotFoundException("Machine", request.Id);

        machine.Name = request.Name;
        machine.SerialNumber = request.SerialNumber;
        machine.MachineTypeId = request.MachineTypeId;
        machine.ProductionLineId = request.ProductionLineId;
        machine.PurchaseDate = request.PurchaseDate;
        machine.WarrantyExpiry = request.WarrantyExpiry;
        machine.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
