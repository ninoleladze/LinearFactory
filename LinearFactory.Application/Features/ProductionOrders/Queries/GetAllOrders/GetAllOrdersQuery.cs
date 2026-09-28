using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.ProductionOrders.Queries.GetAllOrders;

public record GetAllOrdersQuery : IRequest<List<ProductionOrderDto>>;
