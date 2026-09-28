using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Machines.Commands.UpdateMachineStatus;

public class UpdateMachineStatusCommandHandler : IRequestHandler<UpdateMachineStatusCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateMachineStatusCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateMachineStatusCommand request, CancellationToken cancellationToken)
    {
        var machine = await _context.Machines.FindAsync(new object[] { request.Id }, cancellationToken)
            ?? throw new NotFoundException("Machine", request.Id);

        machine.Status = request.Status;
        machine.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
