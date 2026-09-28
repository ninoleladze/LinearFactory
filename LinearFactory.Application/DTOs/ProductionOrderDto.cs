using LinearFactory.Domain.Enums;

namespace LinearFactory.Application.DTOs;

public class ProductionOrderDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public int Quantity { get; set; }
    public OrderStatus Status { get; set; }
    public int Priority { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public int AssignedEmployeeId { get; set; }
    public string? AssignedEmployeeName { get; set; }
    public int ProductionLineId { get; set; }
    public string? ProductionLineName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
