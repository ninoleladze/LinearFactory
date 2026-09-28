namespace LinearFactory.Application.DTOs.Dashboard;

public class ProductionOverviewDto
{
    public int ActiveOrders { get; set; }
    public int CompletedToday { get; set; }
    public int PendingOrders { get; set; }
    public double CompletionPercentage { get; set; }
    public int TotalQuantityProducedToday { get; set; }
}
