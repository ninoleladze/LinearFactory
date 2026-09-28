using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.ProductionOrders.Commands.UpdateProductionOrder;

public class UpdateProductionOrderCommandHandler : IRequestHandler<UpdateProductionOrderCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductionOrderCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateProductionOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.ProductionOrders.FindAsync(new object[] { request.Id }, cancellationToken)
            ?? throw new NotFoundException("ProductionOrder", request.Id);

        order.Quantity = request.Quantity;
        order.Priority = request.Priority;
        order.StartDate = request.StartDate;
        order.DueDate = request.DueDate;
        order.AssignedEmployeeId = request.AssignedEmployeeId;

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
