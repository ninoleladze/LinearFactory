using LinearFactory.Application.DTOs.Dashboard;
using LinearFactory.Domain.Enums;

using LinearFactory.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Dashboard.Queries.GetProductionOverview;

public class GetProductionOverviewQueryHandler : IRequestHandler<GetProductionOverviewQuery, ProductionOverviewDto>
{
    private readonly IApplicationDbContext _context;

    public GetProductionOverviewQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ProductionOverviewDto> Handle(GetProductionOverviewQuery request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var orders = await _context.ProductionOrders.ToListAsync(cancellationToken);

        var active = orders.Count(o => o.Status == OrderStatus.InProgress);
        var completedToday = orders.Count(o => o.Status == OrderStatus.Completed && o.CompletedDate.HasValue && o.CompletedDate.Value.Date == today);
        var pending = orders.Count(o => o.Status == OrderStatus.Pending);
        var total = orders.Count;
        var completed = orders.Count(o => o.Status == OrderStatus.Completed);

        return new ProductionOverviewDto
        {
            ActiveOrders = active,
            CompletedToday = completedToday,
            PendingOrders = pending,
            CompletionPercentage = total > 0 ? (double)completed / total * 100 : 0,
            TotalQuantityProducedToday = orders
                .Where(o => o.Status == OrderStatus.Completed && o.CompletedDate.HasValue && o.CompletedDate.Value.Date == today)
                .Sum(o => o.Quantity)
        };
    }
}
