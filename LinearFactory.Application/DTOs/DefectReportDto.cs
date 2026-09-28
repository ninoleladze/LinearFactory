using LinearFactory.Domain.Enums;

namespace LinearFactory.Application.DTOs;

public class DefectReportDto
{
    public int Id { get; set; }
    public int InspectionId { get; set; }
    public DefectSeverity Severity { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? RootCause { get; set; }
    public string? CorrectiveAction { get; set; }
    public bool IsResolved { get; set; }
    public DateTime CreatedAt { get; set; }
}
