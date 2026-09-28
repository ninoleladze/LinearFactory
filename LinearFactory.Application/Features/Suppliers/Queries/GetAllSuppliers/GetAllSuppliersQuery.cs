using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Suppliers.Queries.GetAllSuppliers;

public record GetAllSuppliersQuery : IRequest<List<SupplierDto>>;
