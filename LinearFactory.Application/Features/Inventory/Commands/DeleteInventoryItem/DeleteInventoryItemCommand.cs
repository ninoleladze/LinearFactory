using MediatR;

namespace LinearFactory.Application.Features.Inventory.Commands.DeleteInventoryItem;

public record DeleteInventoryItemCommand(int Id) : IRequest<Unit>;
