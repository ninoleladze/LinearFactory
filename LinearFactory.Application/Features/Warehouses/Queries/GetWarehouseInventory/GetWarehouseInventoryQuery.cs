using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Warehouses.Queries.GetWarehouseInventory;

public record GetWarehouseInventoryQuery(int WarehouseId) : IRequest<List<InventoryItemDto>>;
