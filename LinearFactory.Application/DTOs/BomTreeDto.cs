namespace LinearFactory.Application.DTOs;

public class BomTreeDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string UnitOfMeasure { get; set; } = string.Empty;
    public List<BomTreeDto> Children { get; set; } = new();
}
