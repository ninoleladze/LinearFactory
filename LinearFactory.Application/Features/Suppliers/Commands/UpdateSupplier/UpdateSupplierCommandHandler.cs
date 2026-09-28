using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Suppliers.Commands.UpdateSupplier;

public class UpdateSupplierCommandHandler : IRequestHandler<UpdateSupplierCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateSupplierCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await _context.Suppliers.FindAsync(new object[] { request.Id }, cancellationToken)
            ?? throw new NotFoundException("Supplier", request.Id);

        supplier.CompanyName = request.CompanyName;
        supplier.ContactPerson = request.ContactPerson;
        supplier.Email = request.Email;
        supplier.Phone = request.Phone;
        supplier.Country = request.Country;
        supplier.Rating = request.Rating;
        supplier.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
