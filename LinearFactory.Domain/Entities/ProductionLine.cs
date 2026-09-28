using LinearFactory.Domain.Common;

namespace LinearFactory.Domain.Entities;

public class ProductionLine : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Machine> Machines { get; set; } = new List<Machine>();
    public ICollection<WorkShift> WorkShifts { get; set; } = new List<WorkShift>();
    public ICollection<ProductionOrder> ProductionOrders { get; set; } = new List<ProductionOrder>();
}
