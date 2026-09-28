using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Entities;

using MediatR;

namespace LinearFactory.Application.Features.Warehouses.Commands.CreateWarehouse;

public class CreateWarehouseCommandHandler : IRequestHandler<CreateWarehouseCommand, WarehouseDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateWarehouseCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<WarehouseDto> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = new Warehouse
        {
            Name = request.Name,
            Location = request.Location,
            TotalCapacity = request.TotalCapacity,
            ManagerId = request.ManagerId
        };
        _context.Warehouses.Add(warehouse);
        await _context.SaveChangesAsync(cancellationToken);
        if (warehouse.ManagerId.HasValue)
            await _context.Entry(warehouse).Reference(w => w.Manager).LoadAsync(cancellationToken);
        return _mapper.Map<WarehouseDto>(warehouse);
    }
}
