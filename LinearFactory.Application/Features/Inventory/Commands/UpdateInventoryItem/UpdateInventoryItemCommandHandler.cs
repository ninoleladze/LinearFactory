using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Inventory.Commands.UpdateInventoryItem;

public class UpdateInventoryItemCommandHandler : IRequestHandler<UpdateInventoryItemCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateInventoryItemCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateInventoryItemCommand request, CancellationToken cancellationToken)
    {
        var item = await _context.InventoryItems.FindAsync(new object[] { request.Id }, cancellationToken)
            ?? throw new NotFoundException("InventoryItem", request.Id);

        item.MinimumStock = request.MinimumStock;
        item.MaximumStock = request.MaximumStock;
        item.UnitCost = request.UnitCost;

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
