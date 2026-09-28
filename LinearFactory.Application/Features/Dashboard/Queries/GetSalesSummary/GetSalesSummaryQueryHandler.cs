using LinearFactory.Application.DTOs.Dashboard;

using LinearFactory.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Dashboard.Queries.GetSalesSummary;

public class GetSalesSummaryQueryHandler : IRequestHandler<GetSalesSummaryQuery, SalesSummaryDto>
{
    private readonly IApplicationDbContext _context;

    public GetSalesSummaryQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<SalesSummaryDto> Handle(GetSalesSummaryQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var today = now.Date;
        var weekStart = today.AddDays(-(int)today.DayOfWeek);
        var monthStart = new DateTime(today.Year, today.Month, 1);

        var orders = await _context.SalesOrders.ToListAsync(cancellationToken);

        return new SalesSummaryDto
        {
            OrdersToday = orders.Count(o => o.OrderDate.Date == today),
            OrdersThisWeek = orders.Count(o => o.OrderDate >= weekStart),
            OrdersThisMonth = orders.Count(o => o.OrderDate >= monthStart),
            RevenueToday = orders.Where(o => o.OrderDate.Date == today).Sum(o => o.TotalAmount),
            RevenueThisWeek = orders.Where(o => o.OrderDate >= weekStart).Sum(o => o.TotalAmount),
            RevenueThisMonth = orders.Where(o => o.OrderDate >= monthStart).Sum(o => o.TotalAmount)
        };
    }
}
