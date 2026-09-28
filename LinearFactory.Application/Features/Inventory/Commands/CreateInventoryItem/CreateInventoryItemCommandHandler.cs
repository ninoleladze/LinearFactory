using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Entities;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Inventory.Commands.CreateInventoryItem;

public class CreateInventoryItemCommandHandler : IRequestHandler<CreateInventoryItemCommand, InventoryItemDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateInventoryItemCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<InventoryItemDto> Handle(CreateInventoryItemCommand request, CancellationToken cancellationToken)
    {
        var item = new InventoryItem
        {
            ProductId = request.ProductId,
            WarehouseZoneId = request.WarehouseZoneId,
            Quantity = request.Quantity,
            MinimumStock = request.MinimumStock,
            MaximumStock = request.MaximumStock,
            UnitCost = request.UnitCost
        };
        _context.InventoryItems.Add(item);
        await _context.SaveChangesAsync(cancellationToken);
        await _context.Entry(item).Reference(i => i.Product).LoadAsync(cancellationToken);
        await _context.Entry(item).Reference(i => i.WarehouseZone).Query()
            .Include(z => z.Warehouse).LoadAsync(cancellationToken);
        return _mapper.Map<InventoryItemDto>(item);
    }
}
