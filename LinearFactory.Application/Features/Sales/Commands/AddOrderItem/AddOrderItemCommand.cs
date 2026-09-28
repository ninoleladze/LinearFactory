using MediatR;

namespace LinearFactory.Application.Features.Sales.Commands.AddOrderItem;

public record AddOrderItemCommand(int SalesOrderId, int ProductId, int Quantity, decimal Discount) : IRequest<Unit>;
