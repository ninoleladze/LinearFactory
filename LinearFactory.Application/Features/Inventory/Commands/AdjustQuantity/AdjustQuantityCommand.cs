using LinearFactory.Domain.Enums;
using MediatR;

namespace LinearFactory.Application.Features.Inventory.Commands.AdjustQuantity;

public record AdjustQuantityCommand(
    int InventoryItemId,
    int QuantityDelta,
    string? ReferenceNumber,
    int? PerformedById
) : IRequest<Unit>;
