using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Customers.Commands.CreateCustomer;

public record CreateCustomerCommand(
    string CompanyName,
    string ContactPerson,
    string Email,
    string Phone,
    string? TaxId,
    decimal CreditLimit
) : IRequest<CustomerDto>;
