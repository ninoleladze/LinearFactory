using LinearFactory.Domain.Common;

namespace LinearFactory.Domain.Entities;

public class ShipmentItem : BaseEntity
{
    public int ShipmentId { get; set; }
    public Shipment Shipment { get; set; } = null!;

    public int SalesOrderItemId { get; set; }
    public SalesOrderItem SalesOrderItem { get; set; } = null!;

    public int Quantity { get; set; }
}
