using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Sales.Commands.UpdateOrderItemQuantity;

public class UpdateOrderItemQuantityCommandHandler : IRequestHandler<UpdateOrderItemQuantityCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateOrderItemQuantityCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateOrderItemQuantityCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.SalesOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == request.SalesOrderId, cancellationToken)
            ?? throw new NotFoundException("SalesOrder", request.SalesOrderId);

        var item = order.Items.FirstOrDefault(i => i.Id == request.OrderItemId)
            ?? throw new NotFoundException("SalesOrderItem", request.OrderItemId);

        item.Quantity = request.Quantity;
        item.LineTotal = request.Quantity * item.UnitPrice * (1 - item.Discount / 100);

        order.SubTotal = order.Items.Sum(i => i.LineTotal);
        order.TaxAmount = order.SubTotal * 0.18m;
        order.TotalAmount = order.SubTotal + order.TaxAmount;

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
