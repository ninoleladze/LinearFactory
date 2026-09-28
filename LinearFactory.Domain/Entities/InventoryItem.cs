using LinearFactory.Domain.Common;

namespace LinearFactory.Domain.Entities;

public class InventoryItem : BaseEntity
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int WarehouseZoneId { get; set; }
    public WarehouseZone WarehouseZone { get; set; } = null!;

    public int Quantity { get; set; }
    public int MinimumStock { get; set; }
    public int MaximumStock { get; set; }
    public decimal UnitCost { get; set; }

    public ICollection<InventoryTransaction> Transactions { get; set; } = new List<InventoryTransaction>();
}
