using MediatR;

namespace LinearFactory.Application.Features.Sales.Commands.RemoveOrderItem;

public record RemoveOrderItemCommand(int SalesOrderId, int OrderItemId) : IRequest<Unit>;
