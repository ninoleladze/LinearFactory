using LinearFactory.Domain.Common;

namespace LinearFactory.Domain.Entities;

public class Department : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public int? ManagerId { get; set; }
    public Employee? Manager { get; set; }

    public string Location { get; set; } = string.Empty;
    public decimal Budget { get; set; }

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
