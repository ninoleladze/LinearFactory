using LinearFactory.Domain.Common;
using LinearFactory.Domain.Enums;

namespace LinearFactory.Domain.Entities;

public class ProductionOrder : BaseEntity
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public int Priority { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? CompletedDate { get; set; }

    public int AssignedEmployeeId { get; set; }
    public Employee AssignedEmployee { get; set; } = null!;

    public int ProductionLineId { get; set; }
    public ProductionLine ProductionLine { get; set; } = null!;

    public ICollection<ProductionStep> Steps { get; set; } = new List<ProductionStep>();
    public ICollection<QualityInspection> Inspections { get; set; } = new List<QualityInspection>();
}
