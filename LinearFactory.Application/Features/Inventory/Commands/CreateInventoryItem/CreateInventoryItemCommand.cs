using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Inventory.Commands.CreateInventoryItem;

public record CreateInventoryItemCommand(
    int ProductId,
    int WarehouseZoneId,
    int Quantity,
    int MinimumStock,
    int MaximumStock,
    decimal UnitCost
) : IRequest<InventoryItemDto>;
