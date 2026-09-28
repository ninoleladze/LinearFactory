using MediatR;

namespace LinearFactory.Application.Features.Sales.Commands.CancelSalesOrder;

public record CancelSalesOrderCommand(int Id) : IRequest<Unit>;
