using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Enums;
using MediatR;

namespace LinearFactory.Application.Features.Suppliers.Queries.GetPurchaseOrders;

public record GetPurchaseOrdersQuery(OrderStatus? Status) : IRequest<List<PurchaseOrderDto>>;
