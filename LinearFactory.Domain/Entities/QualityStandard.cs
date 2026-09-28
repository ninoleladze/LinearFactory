using LinearFactory.Domain.Common;

namespace LinearFactory.Domain.Entities;

public class QualityStandard : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }

    public ICollection<ProductQualityStandard> ProductQualityStandards { get; set; } = new List<ProductQualityStandard>();
}
