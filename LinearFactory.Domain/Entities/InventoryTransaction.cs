using LinearFactory.Domain.Common;
using LinearFactory.Domain.Enums;

namespace LinearFactory.Domain.Entities;

public class InventoryTransaction : BaseEntity
{
    public int InventoryItemId { get; set; }
    public InventoryItem InventoryItem { get; set; } = null!;

    public TransactionType Type { get; set; }
    public int Quantity { get; set; }
    public string? ReferenceNumber { get; set; }

    public int? PerformedById { get; set; }
    public Employee? PerformedBy { get; set; }

    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
}
