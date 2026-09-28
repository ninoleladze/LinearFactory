using LinearFactory.Domain.Common;

namespace LinearFactory.Domain.Entities;

public class MachineTelemetry : BaseEntity
{
    public int MachineId { get; set; }
    public Machine Machine { get; set; } = null!;

    public double Temperature { get; set; }
    public double Vibration { get; set; }
    public double PowerConsumption { get; set; }
    public DateTime Timestamp { get; set; }
}
