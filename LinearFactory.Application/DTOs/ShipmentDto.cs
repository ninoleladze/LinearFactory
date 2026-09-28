using LinearFactory.Domain.Enums;

namespace LinearFactory.Application.DTOs;

public class ShipmentDto
{
    public int Id { get; set; }
    public int SalesOrderId { get; set; }
    public string? OrderNumber { get; set; }
    public int ShippingAddressId { get; set; }
    public ShipmentStatus Status { get; set; }
    public string? TrackingNumber { get; set; }
    public DateTime? ShippedDate { get; set; }
    public DateTime? EstimatedDeliveryDate { get; set; }
    public DateTime? DeliveredDate { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}
