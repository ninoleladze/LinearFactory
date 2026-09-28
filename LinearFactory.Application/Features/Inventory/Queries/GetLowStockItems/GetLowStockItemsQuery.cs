using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Inventory.Queries.GetLowStockItems;

public record GetLowStockItemsQuery : IRequest<List<InventoryItemDto>>;
