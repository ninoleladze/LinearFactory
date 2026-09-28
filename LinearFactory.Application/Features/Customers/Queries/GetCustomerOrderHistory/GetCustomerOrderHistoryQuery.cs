using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Customers.Queries.GetCustomerOrderHistory;

public record GetCustomerOrderHistoryQuery(int CustomerId) : IRequest<List<SalesOrderDto>>;
