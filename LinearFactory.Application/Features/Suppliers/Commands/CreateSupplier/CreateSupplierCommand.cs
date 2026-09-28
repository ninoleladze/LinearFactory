using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Suppliers.Commands.CreateSupplier;

public record CreateSupplierCommand(
    string CompanyName,
    string ContactPerson,
    string Email,
    string Phone,
    string? Country,
    double Rating
) : IRequest<SupplierDto>;
