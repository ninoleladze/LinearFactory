using LinearFactory.Application.Exceptions;
using LinearFactory.Domain.Entities;
using LinearFactory.Domain.Enums;

using LinearFactory.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Shipments.Commands.MarkAsDelivered;

public class MarkAsDeliveredCommandHandler : IRequestHandler<MarkAsDeliveredCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public MarkAsDeliveredCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(MarkAsDeliveredCommand request, CancellationToken cancellationToken)
    {
        var shipment = await _context.Shipments
            .Include(s => s.Items).ThenInclude(si => si.SalesOrderItem)
            .FirstOrDefaultAsync(s => s.Id == request.ShipmentId, cancellationToken)
            ?? throw new NotFoundException("Shipment", request.ShipmentId);

        shipment.Status = ShipmentStatus.Delivered;
        shipment.DeliveredDate = DateTime.UtcNow;

        // Deduct inventory - find inventory items for each product and create outbound transactions
        foreach (var shipItem in shipment.Items)
        {
            var productId = shipItem.SalesOrderItem.ProductId;
            var inventoryItems = await _context.InventoryItems
                .Where(ii => ii.ProductId == productId)
                .OrderByDescending(ii => ii.Quantity)
                .ToListAsync(cancellationToken);

            var remaining = shipItem.Quantity;
            foreach (var inv in inventoryItems)
            {
                if (remaining <= 0) break;
                var deduct = Math.Min(inv.Quantity, remaining);
                inv.Quantity -= deduct;
                remaining -= deduct;

                _context.InventoryTransactions.Add(new InventoryTransaction
                {
                    InventoryItemId = inv.Id,
                    Type = TransactionType.Outbound,
                    Quantity = deduct,
                    ReferenceNumber = $"SHIP-{shipment.Id}",
                    TransactionDate = DateTime.UtcNow
                });
            }
        }

        // Update sales order status
        var salesOrder = await _context.SalesOrders.FindAsync(new object[] { shipment.SalesOrderId }, cancellationToken);
        if (salesOrder != null)
            salesOrder.Status = SalesOrderStatus.Delivered;

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
