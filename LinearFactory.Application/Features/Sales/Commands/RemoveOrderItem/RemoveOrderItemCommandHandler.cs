using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Sales.Commands.RemoveOrderItem;

public class RemoveOrderItemCommandHandler : IRequestHandler<RemoveOrderItemCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public RemoveOrderItemCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(RemoveOrderItemCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.SalesOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == request.SalesOrderId, cancellationToken)
            ?? throw new NotFoundException("SalesOrder", request.SalesOrderId);

        var item = order.Items.FirstOrDefault(i => i.Id == request.OrderItemId)
            ?? throw new NotFoundException("SalesOrderItem", request.OrderItemId);

        order.Items.Remove(item);
        order.SubTotal = order.Items.Sum(i => i.LineTotal);
        order.TaxAmount = order.SubTotal * 0.18m;
        order.TotalAmount = order.SubTotal + order.TaxAmount;

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
