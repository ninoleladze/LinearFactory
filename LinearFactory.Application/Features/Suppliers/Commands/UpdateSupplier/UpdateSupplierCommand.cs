using MediatR;

namespace LinearFactory.Application.Features.Suppliers.Commands.UpdateSupplier;

public record UpdateSupplierCommand(
    int Id,
    string CompanyName,
    string ContactPerson,
    string Email,
    string Phone,
    string? Country,
    double Rating,
    bool IsActive
) : IRequest<Unit>;
