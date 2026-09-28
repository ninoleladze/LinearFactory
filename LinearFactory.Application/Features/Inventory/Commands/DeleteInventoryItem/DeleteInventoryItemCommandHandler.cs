using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Inventory.Commands.DeleteInventoryItem;

public class DeleteInventoryItemCommandHandler : IRequestHandler<DeleteInventoryItemCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public DeleteInventoryItemCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(DeleteInventoryItemCommand request, CancellationToken cancellationToken)
    {
        var item = await _context.InventoryItems.FindAsync(new object[] { request.Id }, cancellationToken)
            ?? throw new NotFoundException("InventoryItem", request.Id);

        _context.InventoryItems.Remove(item);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
