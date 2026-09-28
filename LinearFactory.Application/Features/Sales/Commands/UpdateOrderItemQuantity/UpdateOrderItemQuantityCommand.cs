using MediatR;

namespace LinearFactory.Application.Features.Sales.Commands.UpdateOrderItemQuantity;

public record UpdateOrderItemQuantityCommand(int SalesOrderId, int OrderItemId, int Quantity) : IRequest<Unit>;
