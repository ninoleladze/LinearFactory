namespace LinearFactory.Application.DTOs.Dashboard;

public class MachineStatusSummaryDto
{
    public int TotalMachines { get; set; }
    public int Idle { get; set; }
    public int Running { get; set; }
    public int Maintenance { get; set; }
    public int Offline { get; set; }
}
