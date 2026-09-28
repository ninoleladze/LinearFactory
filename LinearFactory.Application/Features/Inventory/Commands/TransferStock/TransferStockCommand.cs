using MediatR;

namespace LinearFactory.Application.Features.Inventory.Commands.TransferStock;

public record TransferStockCommand(
    int FromInventoryItemId,
    int ToInventoryItemId,
    int Quantity,
    string? ReferenceNumber,
    int? PerformedById
) : IRequest<Unit>;
