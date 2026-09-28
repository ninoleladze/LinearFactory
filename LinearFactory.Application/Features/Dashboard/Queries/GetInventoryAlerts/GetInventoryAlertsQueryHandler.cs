using LinearFactory.Application.DTOs.Dashboard;

using LinearFactory.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Dashboard.Queries.GetInventoryAlerts;

public class GetInventoryAlertsQueryHandler : IRequestHandler<GetInventoryAlertsQuery, List<InventoryAlertDto>>
{
    private readonly IApplicationDbContext _context;

    public GetInventoryAlertsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<InventoryAlertDto>> Handle(GetInventoryAlertsQuery request, CancellationToken cancellationToken)
    {
        var items = await _context.InventoryItems
            .Include(i => i.Product)
            .Include(i => i.WarehouseZone).ThenInclude(z => z.Warehouse)
            .Where(i => i.Quantity <= i.MinimumStock)
            .ToListAsync(cancellationToken);

        return items.Select(i => new InventoryAlertDto
        {
            InventoryItemId = i.Id,
            ProductName = i.Product?.Name ?? string.Empty,
            ProductSKU = i.Product?.SKU ?? string.Empty,
            CurrentQuantity = i.Quantity,
            MinimumStock = i.MinimumStock,
            WarehouseName = i.WarehouseZone?.Warehouse?.Name ?? string.Empty,
            ZoneName = i.WarehouseZone?.ZoneName ?? string.Empty
        }).ToList();
    }
}
