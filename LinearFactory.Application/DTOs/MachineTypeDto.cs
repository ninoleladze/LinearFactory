namespace LinearFactory.Application.DTOs;

public class MachineTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int ExpectedLifespanYears { get; set; }
    public DateTime CreatedAt { get; set; }
}
