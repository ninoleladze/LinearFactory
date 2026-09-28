using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Sales.Queries.GetAllSalesOrders;

public record GetAllSalesOrdersQuery : IRequest<List<SalesOrderDto>>;
