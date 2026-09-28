namespace LinearFactory.Application.DTOs;

public class MaintenanceRecordDto
{
    public int Id { get; set; }
    public int MachineId { get; set; }
    public string? MachineName { get; set; }
    public int PerformedById { get; set; }
    public string? PerformedByName { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public double DowntimeHours { get; set; }
    public DateTime PerformedDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
