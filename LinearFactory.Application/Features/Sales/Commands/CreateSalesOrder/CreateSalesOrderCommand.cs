using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Sales.Commands.CreateSalesOrder;

public record CreateSalesOrderItemRequest(int ProductId, int Quantity, decimal Discount = 0);

public record CreateSalesOrderCommand(
    int CustomerId,
    int? ShippingAddressId,
    DateTime? OrderDate,
    string? Notes,
    List<CreateSalesOrderItemRequest> Items
) : IRequest<SalesOrderDto>;
