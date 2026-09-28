using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Inventory.Queries.GetInventoryByWarehouse;

public record GetInventoryByWarehouseQuery(int WarehouseId) : IRequest<List<InventoryItemDto>>;
