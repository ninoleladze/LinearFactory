using LinearFactory.Application.Exceptions;
using LinearFactory.Domain.Enums;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.ProductionOrders.Commands.UpdateOrderStatus;

public class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateOrderStatusCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.ProductionOrders.FindAsync(new object[] { request.Id }, cancellationToken)
            ?? throw new NotFoundException("ProductionOrder", request.Id);

        order.Status = request.Status;
        if (request.Status == OrderStatus.Completed)
            order.CompletedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
