using MediatR;

namespace LinearFactory.Application.Features.Suppliers.Commands.DeleteSupplier;

public record DeleteSupplierCommand(int Id) : IRequest<Unit>;
