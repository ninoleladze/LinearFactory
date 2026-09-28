using MediatR;

namespace LinearFactory.Application.Features.Sales.Commands.UpdateSalesOrder;

public record UpdateSalesOrderCommand(int Id, string? Notes, int ShippingAddressId) : IRequest<Unit>;
