using LinearFactory.Domain.Common;

namespace LinearFactory.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal UnitCost { get; set; }
    public decimal SellingPrice { get; set; }
    public int LeadTimeDays { get; set; }
    public string? ImageUrl { get; set; }
    public string? ThumbnailUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public int CategoryId { get; set; }
    public ProductCategory Category { get; set; } = null!;

    public ICollection<BomItem> BomItems { get; set; } = new List<BomItem>();
    public ICollection<ProductSupplier> ProductSuppliers { get; set; } = new List<ProductSupplier>();
    public ICollection<ProductQualityStandard> ProductQualityStandards { get; set; } = new List<ProductQualityStandard>();
    public ICollection<SalesOrderItem> SalesOrderItems { get; set; } = new List<SalesOrderItem>();
    public ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();
    public ICollection<PriceListItem> PriceListItems { get; set; } = new List<PriceListItem>();
}
