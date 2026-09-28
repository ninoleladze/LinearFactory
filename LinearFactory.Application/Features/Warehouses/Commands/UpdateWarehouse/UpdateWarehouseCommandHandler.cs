using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Warehouses.Commands.UpdateWarehouse;

public class UpdateWarehouseCommandHandler : IRequestHandler<UpdateWarehouseCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateWarehouseCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await _context.Warehouses.FindAsync(new object[] { request.Id }, cancellationToken)
            ?? throw new NotFoundException("Warehouse", request.Id);

        warehouse.Name = request.Name;
        warehouse.Location = request.Location;
        warehouse.TotalCapacity = request.TotalCapacity;
        warehouse.ManagerId = request.ManagerId;

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
