namespace LinearFactory.Domain.Entities;

public class ProductQualityStandard
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int QualityStandardId { get; set; }
    public QualityStandard QualityStandard { get; set; } = null!;

    public decimal? MinThreshold { get; set; }
    public decimal? MaxThreshold { get; set; }
}
