using LinearFactory.Domain.Common;

namespace LinearFactory.Domain.Entities;

public class SalesOrderItem : BaseEntity
{
    public int SalesOrderId { get; set; }
    public SalesOrder SalesOrder { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal LineTotal { get; set; }

    public ICollection<ShipmentItem> ShipmentItems { get; set; } = new List<ShipmentItem>();
}
