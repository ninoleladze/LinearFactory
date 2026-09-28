using LinearFactory.Domain.Enums;

namespace LinearFactory.Application.DTOs;

public class QualityInspectionDto
{
    public int Id { get; set; }
    public int ProductionOrderId { get; set; }
    public string? ProductionOrderProductName { get; set; }
    public int InspectorId { get; set; }
    public string? InspectorName { get; set; }
    public DateTime InspectionDate { get; set; }
    public InspectionResult Result { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}
