using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.ProductionOrders.Queries.GetOrderById;

public record GetOrderByIdQuery(int Id) : IRequest<ProductionOrderDetailDto>;
