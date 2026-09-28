namespace LinearFactory.Application.DTOs;

public class CertificationDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string IssuingAuthority { get; set; } = string.Empty;
    public int ValidityYears { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}
