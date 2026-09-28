using LinearFactory.Domain.Common;
using LinearFactory.Domain.Enums;

namespace LinearFactory.Domain.Entities;

public class QualityInspection : BaseEntity
{
    public int ProductionOrderId { get; set; }
    public ProductionOrder ProductionOrder { get; set; } = null!;

    public int InspectorId { get; set; }
    public Employee Inspector { get; set; } = null!;

    public DateTime InspectionDate { get; set; }
    public InspectionResult Result { get; set; }
    public string? Notes { get; set; }

    public ICollection<DefectReport> DefectReports { get; set; } = new List<DefectReport>();
}
