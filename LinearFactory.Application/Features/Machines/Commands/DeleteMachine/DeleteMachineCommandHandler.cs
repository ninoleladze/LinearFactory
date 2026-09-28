using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Machines.Commands.DeleteMachine;

public class DeleteMachineCommandHandler : IRequestHandler<DeleteMachineCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public DeleteMachineCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(DeleteMachineCommand request, CancellationToken cancellationToken)
    {
        var machine = await _context.Machines.FindAsync(new object[] { request.Id }, cancellationToken)
            ?? throw new NotFoundException("Machine", request.Id);

        _context.Machines.Remove(machine);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
