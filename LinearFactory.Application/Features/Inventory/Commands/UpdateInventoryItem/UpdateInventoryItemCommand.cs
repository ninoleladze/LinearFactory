using MediatR;

namespace LinearFactory.Application.Features.Inventory.Commands.UpdateInventoryItem;

public record UpdateInventoryItemCommand(
    int Id,
    int MinimumStock,
    int MaximumStock,
    decimal UnitCost
) : IRequest<Unit>;
