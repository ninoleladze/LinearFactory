using LinearFactory.Domain.Common;

namespace LinearFactory.Domain.Entities;

public class PriceList : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Currency { get; set; } = "GEL";
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<PriceListItem> Items { get; set; } = new List<PriceListItem>();
}
