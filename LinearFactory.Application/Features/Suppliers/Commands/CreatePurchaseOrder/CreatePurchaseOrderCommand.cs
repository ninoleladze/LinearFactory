using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Suppliers.Commands.CreatePurchaseOrder;

public record CreatePurchaseOrderItemRequest(int ProductId, int Quantity, decimal UnitPrice);

public record CreatePurchaseOrderCommand(
    int SupplierId,
    DateTime OrderDate,
    DateTime ExpectedDeliveryDate,
    string? Notes,
    List<CreatePurchaseOrderItemRequest> Items
) : IRequest<PurchaseOrderDto>;
