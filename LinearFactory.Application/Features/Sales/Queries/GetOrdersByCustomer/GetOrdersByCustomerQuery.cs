using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Sales.Queries.GetOrdersByCustomer;

public record GetOrdersByCustomerQuery(int CustomerId) : IRequest<List<SalesOrderDto>>;
