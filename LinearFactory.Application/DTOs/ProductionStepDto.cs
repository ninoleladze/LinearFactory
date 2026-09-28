using LinearFactory.Domain.Enums;

namespace LinearFactory.Application.DTOs;

public class ProductionStepDto
{
    public int Id { get; set; }
    public int ProductionOrderId { get; set; }
    public int StepNumber { get; set; }
    public string Description { get; set; } = string.Empty;
    public int MachineId { get; set; }
    public string? MachineName { get; set; }
    public TimeSpan EstimatedDuration { get; set; }
    public TimeSpan? ActualDuration { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
