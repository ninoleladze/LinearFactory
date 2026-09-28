namespace LinearFactory.Application.DTOs;

public class MaintenanceScheduleDto
{
    public int Id { get; set; }
    public int MachineId { get; set; }
    public string? MachineName { get; set; }
    public DateTime NextServiceDate { get; set; }
    public int IntervalDays { get; set; }
    public DateTime? LastServiceDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
