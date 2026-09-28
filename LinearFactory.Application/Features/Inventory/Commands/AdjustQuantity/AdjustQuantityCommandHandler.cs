using LinearFactory.Application.Exceptions;
using LinearFactory.Domain.Entities;
using LinearFactory.Domain.Enums;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Inventory.Commands.AdjustQuantity;

public class AdjustQuantityCommandHandler : IRequestHandler<AdjustQuantityCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public AdjustQuantityCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(AdjustQuantityCommand request, CancellationToken cancellationToken)
    {
        var item = await _context.InventoryItems.FindAsync(new object[] { request.InventoryItemId }, cancellationToken)
            ?? throw new NotFoundException("InventoryItem", request.InventoryItemId);

        item.Quantity += request.QuantityDelta;

        var transaction = new InventoryTransaction
        {
            InventoryItemId = item.Id,
            Type = TransactionType.Adjustment,
            Quantity = Math.Abs(request.QuantityDelta),
            ReferenceNumber = request.ReferenceNumber,
            PerformedById = request.PerformedById,
            TransactionDate = DateTime.UtcNow
        };
        _context.InventoryTransactions.Add(transaction);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
