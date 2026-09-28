using MediatR;

namespace LinearFactory.Application.Features.Customers.Commands.UpdateCustomer;

public record UpdateCustomerCommand(
    int Id,
    string CompanyName,
    string ContactPerson,
    string Email,
    string Phone,
    string? TaxId,
    decimal CreditLimit,
    bool IsActive
) : IRequest<Unit>;
