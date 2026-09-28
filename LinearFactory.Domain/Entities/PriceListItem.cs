using LinearFactory.Domain.Common;

namespace LinearFactory.Domain.Entities;

public class PriceListItem : BaseEntity
{
    public int PriceListId { get; set; }
    public PriceList PriceList { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public decimal Price { get; set; }
    public int MinQuantity { get; set; } = 1;
    public decimal Discount { get; set; } = 0;
}
