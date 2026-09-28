using LinearFactory.Domain.Common;

namespace LinearFactory.Domain.Entities;

public class MachineType : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int ExpectedLifespanYears { get; set; }

    public ICollection<Machine> Machines { get; set; } = new List<Machine>();
}
