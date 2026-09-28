using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Shipments.Commands.UpdateShipmentStatus;

public class UpdateShipmentStatusCommandHandler : IRequestHandler<UpdateShipmentStatusCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateShipmentStatusCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateShipmentStatusCommand request, CancellationToken cancellationToken)
    {
        var shipment = await _context.Shipments.FindAsync(new object[] { request.ShipmentId }, cancellationToken)
            ?? throw new NotFoundException("Shipment", request.ShipmentId);

        shipment.Status = request.Status;
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
