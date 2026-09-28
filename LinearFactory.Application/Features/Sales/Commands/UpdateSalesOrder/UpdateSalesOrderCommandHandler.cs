using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Sales.Commands.UpdateSalesOrder;

public class UpdateSalesOrderCommandHandler : IRequestHandler<UpdateSalesOrderCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateSalesOrderCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateSalesOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.SalesOrders.FindAsync(new object[] { request.Id }, cancellationToken)
            ?? throw new NotFoundException("SalesOrder", request.Id);

        order.Notes = request.Notes;
        order.ShippingAddressId = request.ShippingAddressId;
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
