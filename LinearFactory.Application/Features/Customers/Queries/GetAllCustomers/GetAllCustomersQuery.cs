using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Customers.Queries.GetAllCustomers;

public record GetAllCustomersQuery : IRequest<List<CustomerDto>>;
