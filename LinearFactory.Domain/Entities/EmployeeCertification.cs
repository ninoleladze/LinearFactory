namespace LinearFactory.Domain.Entities;

public class EmployeeCertification
{
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public int CertificationId { get; set; }
    public Certification Certification { get; set; } = null!;

    public DateTime ObtainedDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string? CertificateNumber { get; set; }
}
