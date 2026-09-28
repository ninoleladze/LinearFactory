namespace LinearFactory.Application.DTOs;

public class EmployeeCertificationDto
{
    public int EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public int CertificationId { get; set; }
    public string? CertificationName { get; set; }
    public DateTime ObtainedDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string? CertificateNumber { get; set; }
}
