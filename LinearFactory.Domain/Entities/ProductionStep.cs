using LinearFactory.Domain.Common;
using LinearFactory.Domain.Enums;

namespace LinearFactory.Domain.Entities;

public class ProductionStep : BaseEntity
{
    public int ProductionOrderId { get; set; }
    public ProductionOrder ProductionOrder { get; set; } = null!;

    public int StepNumber { get; set; }
    public string Description { get; set; } = string.Empty;

    public int MachineId { get; set; }
    public Machine Machine { get; set; } = null!;

    public TimeSpan EstimatedDuration { get; set; }
    public TimeSpan? ActualDuration { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
}
