using LinearFactory.Domain.Common;
using LinearFactory.Domain.Enums;

namespace LinearFactory.Domain.Entities;

public class Shipment : BaseEntity
{
    public int SalesOrderId { get; set; }
    public SalesOrder SalesOrder { get; set; } = null!;

    public int ShippingAddressId { get; set; }
    public ShippingAddress ShippingAddress { get; set; } = null!;

    public ShipmentStatus Status { get; set; } = ShipmentStatus.Preparing;
    public string? TrackingNumber { get; set; }
    public DateTime? ShippedDate { get; set; }
    public DateTime? EstimatedDeliveryDate { get; set; }
    public DateTime? DeliveredDate { get; set; }
    public string? Notes { get; set; }

    public ICollection<ShipmentItem> Items { get; set; } = new List<ShipmentItem>();
}
