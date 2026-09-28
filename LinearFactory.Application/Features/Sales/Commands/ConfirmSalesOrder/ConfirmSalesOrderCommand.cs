using MediatR;

namespace LinearFactory.Application.Features.Sales.Commands.ConfirmSalesOrder;

public record ConfirmSalesOrderCommand(int Id) : IRequest<Unit>;
