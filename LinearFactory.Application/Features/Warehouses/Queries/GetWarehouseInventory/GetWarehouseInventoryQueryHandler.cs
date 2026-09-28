using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Warehouses.Queries.GetWarehouseInventory;

public class GetWarehouseInventoryQueryHandler : IRequestHandler<GetWarehouseInventoryQuery, List<InventoryItemDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetWarehouseInventoryQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<InventoryItemDto>> Handle(GetWarehouseInventoryQuery request, CancellationToken cancellationToken)
    {
        var items = await _context.InventoryItems
            .Include(i => i.Product)
            .Include(i => i.WarehouseZone).ThenInclude(z => z.Warehouse)
            .Where(i => i.WarehouseZone.WarehouseId == request.WarehouseId)
            .ToListAsync(cancellationToken);
        return _mapper.Map<List<InventoryItemDto>>(items);
    }
}
