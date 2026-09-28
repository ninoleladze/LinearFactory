using LinearFactory.Domain.Common;
using LinearFactory.Domain.Enums;

namespace LinearFactory.Domain.Entities;

public class DefectReport : BaseEntity
{
    public int InspectionId { get; set; }
    public QualityInspection Inspection { get; set; } = null!;

    public DefectSeverity Severity { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? RootCause { get; set; }
    public string? CorrectiveAction { get; set; }
    public bool IsResolved { get; set; } = false;
}
