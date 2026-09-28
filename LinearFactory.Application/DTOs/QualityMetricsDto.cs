namespace LinearFactory.Application.DTOs;

public class QualityMetricsDto
{
    public int TotalInspections { get; set; }
    public int PassedCount { get; set; }
    public int FailedCount { get; set; }
    public int NeedsReviewCount { get; set; }
    public double PassRate { get; set; }
    public int TotalDefects { get; set; }
    public int CriticalDefects { get; set; }
    public int HighDefects { get; set; }
    public int MediumDefects { get; set; }
    public int LowDefects { get; set; }
    public int UnresolvedDefects { get; set; }
}
