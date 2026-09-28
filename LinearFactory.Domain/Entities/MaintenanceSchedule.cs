using LinearFactory.Domain.Common;

namespace LinearFactory.Domain.Entities;

public class MaintenanceSchedule : BaseEntity
{
    public int MachineId { get; set; }
    public Machine Machine { get; set; } = null!;

    public DateTime NextServiceDate { get; set; }
    public int IntervalDays { get; set; }
    public DateTime? LastServiceDate { get; set; }
}
