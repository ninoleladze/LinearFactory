namespace LinearFactory.Application.DTOs.Dashboard;

public class RevenueReportDto
{
    public string Period { get; set; } = string.Empty;
    public decimal TotalRevenue { get; set; }
    public decimal TotalCost { get; set; }
    public decimal GrossProfit { get; set; }
    public double ProfitMargin { get; set; }
    public List<RevenueReportItemDto> Items { get; set; } = new();
}

public class RevenueReportItemDto
{
    public string Label { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public decimal Cost { get; set; }
    public decimal Profit { get; set; }
}
