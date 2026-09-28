using LinearFactory.Domain.Common;
using LinearFactory.Domain.Enums;

namespace LinearFactory.Domain.Entities;

public class Machine : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;

    public int MachineTypeId { get; set; }
    public MachineType MachineType { get; set; } = null!;

    public MachineStatus Status { get; set; } = MachineStatus.Idle;

    public int ProductionLineId { get; set; }
    public ProductionLine ProductionLine { get; set; } = null!;

    public DateTime PurchaseDate { get; set; }
    public DateTime? WarrantyExpiry { get; set; }
    public string? ImageUrl { get; set; }

    public MaintenanceSchedule? MaintenanceSchedule { get; set; }

    public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
    public ICollection<MachineTelemetry> Telemetries { get; set; } = new List<MachineTelemetry>();
    public ICollection<ProductionStep> ProductionSteps { get; set; } = new List<ProductionStep>();
}
