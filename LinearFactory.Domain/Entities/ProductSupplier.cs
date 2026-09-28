namespace LinearFactory.Domain.Entities;

public class ProductSupplier
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    public decimal UnitPrice { get; set; }
    public int LeadTimeDays { get; set; }
    public bool IsPreferred { get; set; } = false;
}
