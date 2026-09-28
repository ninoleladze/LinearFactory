using LinearFactory.Domain.Common;

namespace LinearFactory.Domain.Entities;

public class MaintenanceRecord : BaseEntity
{
    public int MachineId { get; set; }
    public Machine Machine { get; set; } = null!;

    public int PerformedById { get; set; }
    public Employee PerformedBy { get; set; } = null!;

    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public double DowntimeHours { get; set; }
    public DateTime PerformedDate { get; set; }
}
