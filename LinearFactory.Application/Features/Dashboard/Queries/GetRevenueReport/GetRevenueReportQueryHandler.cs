using LinearFactory.Application.DTOs.Dashboard;

using LinearFactory.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Dashboard.Queries.GetRevenueReport;

public class GetRevenueReportQueryHandler : IRequestHandler<GetRevenueReportQuery, RevenueReportDto>
{
    private readonly IApplicationDbContext _context;

    public GetRevenueReportQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<RevenueReportDto> Handle(GetRevenueReportQuery request, CancellationToken cancellationToken)
    {
        var orders = await _context.SalesOrders
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .ToListAsync(cancellationToken);

        var now = DateTime.UtcNow;
        IEnumerable<RevenueReportItemDto> items;

        if (request.Period.Equals("daily", StringComparison.OrdinalIgnoreCase))
        {
            items = orders
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new RevenueReportItemDto
                {
                    Label = g.Key.ToString("yyyy-MM-dd"),
                    Revenue = g.Sum(o => o.TotalAmount),
                    Cost = g.SelectMany(o => o.Items).Sum(i => i.Quantity * (i.Product?.UnitCost ?? 0)),
                    Profit = g.Sum(o => o.TotalAmount) - g.SelectMany(o => o.Items).Sum(i => i.Quantity * (i.Product?.UnitCost ?? 0))
                }).ToList();
        }
        else if (request.Period.Equals("monthly", StringComparison.OrdinalIgnoreCase))
        {
            items = orders
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new RevenueReportItemDto
                {
                    Label = $"{g.Key.Year}-{g.Key.Month:D2}",
                    Revenue = g.Sum(o => o.TotalAmount),
                    Cost = g.SelectMany(o => o.Items).Sum(i => i.Quantity * (i.Product?.UnitCost ?? 0)),
                    Profit = g.Sum(o => o.TotalAmount) - g.SelectMany(o => o.Items).Sum(i => i.Quantity * (i.Product?.UnitCost ?? 0))
                }).ToList();
        }
        else
        {
            items = orders
                .GroupBy(o => new { o.OrderDate.Year, Week = System.Globalization.ISOWeek.GetWeekOfYear(o.OrderDate) })
                .Select(g => new RevenueReportItemDto
                {
                    Label = $"{g.Key.Year}-W{g.Key.Week:D2}",
                    Revenue = g.Sum(o => o.TotalAmount),
                    Cost = g.SelectMany(o => o.Items).Sum(i => i.Quantity * (i.Product?.UnitCost ?? 0)),
                    Profit = g.Sum(o => o.TotalAmount) - g.SelectMany(o => o.Items).Sum(i => i.Quantity * (i.Product?.UnitCost ?? 0))
                }).ToList();
        }

        var totalRevenue = items.Sum(i => i.Revenue);
        var totalCost = items.Sum(i => i.Cost);
        var grossProfit = totalRevenue - totalCost;

        return new RevenueReportDto
        {
            Period = request.Period,
            TotalRevenue = totalRevenue,
            TotalCost = totalCost,
            GrossProfit = grossProfit,
            ProfitMargin = totalRevenue > 0 ? (double)(grossProfit / totalRevenue) * 100 : 0,
            Items = items.ToList()
        };
    }
}
