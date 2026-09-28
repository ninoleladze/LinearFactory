namespace LinearFactory.Application.DTOs;

public class PriceListItemDto
{
    public int Id { get; set; }
    public int PriceListId { get; set; }
    public string? PriceListName { get; set; }
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public decimal Price { get; set; }
    public int MinQuantity { get; set; }
    public decimal Discount { get; set; }
}
