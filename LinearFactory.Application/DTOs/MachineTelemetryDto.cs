namespace LinearFactory.Application.DTOs;

public class MachineTelemetryDto
{
    public int Id { get; set; }
    public int MachineId { get; set; }
    public string? MachineName { get; set; }
    public double Temperature { get; set; }
    public double Vibration { get; set; }
    public double PowerConsumption { get; set; }
    public DateTime Timestamp { get; set; }
}
