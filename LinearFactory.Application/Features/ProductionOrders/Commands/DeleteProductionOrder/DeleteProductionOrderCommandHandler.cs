using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.ProductionOrders.Commands.DeleteProductionOrder;

public class DeleteProductionOrderCommandHandler : IRequestHandler<DeleteProductionOrderCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public DeleteProductionOrderCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(DeleteProductionOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.ProductionOrders.FindAsync(new object[] { request.Id }, cancellationToken)
            ?? throw new NotFoundException("ProductionOrder", request.Id);

        _context.ProductionOrders.Remove(order);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
