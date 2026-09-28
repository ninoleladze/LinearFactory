using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Suppliers.Queries.GetSupplierById;

public record GetSupplierByIdQuery(int Id) : IRequest<SupplierDto>;
