using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Customers.Queries.GetCustomerById;

public record GetCustomerByIdQuery(int Id) : IRequest<CustomerDto>;
