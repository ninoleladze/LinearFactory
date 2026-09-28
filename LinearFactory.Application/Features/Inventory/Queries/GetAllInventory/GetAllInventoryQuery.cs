using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Inventory.Queries.GetAllInventory;

public record GetAllInventoryQuery : IRequest<List<InventoryItemDto>>;
