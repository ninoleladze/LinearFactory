namespace LinearFactory.Application.DTOs;

public class ShipmentItemDto
{
    public int Id { get; set; }
    public int ShipmentId { get; set; }
    public int SalesOrderItemId { get; set; }
    public string? ProductName { get; set; }
    public int Quantity { get; set; }
}
