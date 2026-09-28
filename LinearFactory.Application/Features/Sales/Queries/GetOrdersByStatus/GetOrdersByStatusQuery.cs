using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Enums;
using MediatR;

namespace LinearFactory.Application.Features.Sales.Queries.GetOrdersByStatus;

public record GetSalesOrdersByStatusQuery(SalesOrderStatus Status) : IRequest<List<SalesOrderDto>>;
