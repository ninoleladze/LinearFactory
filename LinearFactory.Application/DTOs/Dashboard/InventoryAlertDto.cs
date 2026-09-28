namespace LinearFactory.Application.DTOs.Dashboard;

public class InventoryAlertDto
{
    public int InventoryItemId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSKU { get; set; } = string.Empty;
    public int CurrentQuantity { get; set; }
    public int MinimumStock { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string ZoneName { get; set; } = string.Empty;
}
