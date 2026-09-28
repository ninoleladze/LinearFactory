using LinearFactory.Domain.Common;

namespace LinearFactory.Domain.Entities;

public class Warehouse : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int TotalCapacity { get; set; }

    public int? ManagerId { get; set; }
    public Employee? Manager { get; set; }

    public ICollection<WarehouseZone> Zones { get; set; } = new List<WarehouseZone>();
}
