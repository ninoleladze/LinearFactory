using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Sales.Queries.GetSalesOrderById;

public record GetSalesOrderByIdQuery(int Id) : IRequest<SalesOrderDetailDto>;
