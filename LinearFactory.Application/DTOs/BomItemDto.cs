namespace LinearFactory.Application.DTOs;

public class BomItemDto
{
    public int Id { get; set; }
    public int ParentProductId { get; set; }
    public string? ParentProductName { get; set; }
    public int ChildProductId { get; set; }
    public string? ChildProductName { get; set; }
    public decimal Quantity { get; set; }
    public string UnitOfMeasure { get; set; } = string.Empty;
}
