using LinearFactory.Application.Exceptions;
using LinearFactory.Domain.Entities;
using LinearFactory.Domain.Enums;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Inventory.Commands.TransferStock;

public class TransferStockCommandHandler : IRequestHandler<TransferStockCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public TransferStockCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(TransferStockCommand request, CancellationToken cancellationToken)
    {
        var from = await _context.InventoryItems.FindAsync(new object[] { request.FromInventoryItemId }, cancellationToken)
            ?? throw new NotFoundException("InventoryItem", request.FromInventoryItemId);
        var to = await _context.InventoryItems.FindAsync(new object[] { request.ToInventoryItemId }, cancellationToken)
            ?? throw new NotFoundException("InventoryItem", request.ToInventoryItemId);

        if (from.Quantity < request.Quantity)
            throw new BadRequestException($"Insufficient stock. Available: {from.Quantity}, Requested: {request.Quantity}");

        from.Quantity -= request.Quantity;
        to.Quantity += request.Quantity;

        _context.InventoryTransactions.Add(new InventoryTransaction
        {
            InventoryItemId = from.Id,
            Type = TransactionType.Outbound,
            Quantity = request.Quantity,
            ReferenceNumber = request.ReferenceNumber,
            PerformedById = request.PerformedById,
            TransactionDate = DateTime.UtcNow
        });

        _context.InventoryTransactions.Add(new InventoryTransaction
        {
            InventoryItemId = to.Id,
            Type = TransactionType.Inbound,
            Quantity = request.Quantity,
            ReferenceNumber = request.ReferenceNumber,
            PerformedById = request.PerformedById,
            TransactionDate = DateTime.UtcNow
        });

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
