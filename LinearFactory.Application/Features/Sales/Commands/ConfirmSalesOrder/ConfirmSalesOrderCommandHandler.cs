using LinearFactory.Application.Exceptions;
using LinearFactory.Domain.Enums;

using LinearFactory.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Sales.Commands.ConfirmSalesOrder;

public class ConfirmSalesOrderCommandHandler : IRequestHandler<ConfirmSalesOrderCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public ConfirmSalesOrderCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(ConfirmSalesOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.SalesOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("SalesOrder", request.Id);

        // Check inventory for each item
        foreach (var item in order.Items)
        {
            var inventoryItems = await _context.InventoryItems
                .Include(ii => ii.Product)
                .Where(ii => ii.ProductId == item.ProductId)
                .ToListAsync(cancellationToken);

            var totalAvailable = inventoryItems.Sum(ii => ii.Quantity);

            if (totalAvailable < item.Quantity)
            {
                var product = await _context.Products.FindAsync(new object[] { item.ProductId }, cancellationToken);
                throw new InsufficientStockException(product?.Name ?? item.ProductId.ToString(), totalAvailable, item.Quantity);
            }
        }

        order.Status = SalesOrderStatus.Confirmed;
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
