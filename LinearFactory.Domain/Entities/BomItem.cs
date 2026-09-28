using LinearFactory.Domain.Common;

namespace LinearFactory.Domain.Entities;

public class BomItem : BaseEntity
{
    public int ParentProductId { get; set; }
    public Product ParentProduct { get; set; } = null!;

    public int ChildProductId { get; set; }
    public Product ChildProduct { get; set; } = null!;

    public decimal Quantity { get; set; }
    public string UnitOfMeasure { get; set; } = string.Empty;
}
