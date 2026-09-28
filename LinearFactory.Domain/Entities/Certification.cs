using LinearFactory.Domain.Common;

namespace LinearFactory.Domain.Entities;

public class Certification : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string IssuingAuthority { get; set; } = string.Empty;
    public int ValidityYears { get; set; }
    public string? Description { get; set; }

    public ICollection<EmployeeCertification> EmployeeCertifications { get; set; } = new List<EmployeeCertification>();
}
