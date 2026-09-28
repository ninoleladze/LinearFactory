using LinearFactory.Domain.Enums;

namespace LinearFactory.Application.DTOs;

public class InventoryTransactionDto
{
    public int Id { get; set; }
    public int InventoryItemId { get; set; }
    public TransactionType Type { get; set; }
    public int Quantity { get; set; }
    public string? ReferenceNumber { get; set; }
    public int? PerformedById { get; set; }
    public string? PerformedByName { get; set; }
    public DateTime TransactionDate { get; set; }
}
