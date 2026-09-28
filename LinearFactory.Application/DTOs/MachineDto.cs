using LinearFactory.Domain.Enums;

namespace LinearFactory.Application.DTOs;

public class MachineDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public int MachineTypeId { get; set; }
    public string? MachineTypeName { get; set; }
    public MachineStatus Status { get; set; }
    public int ProductionLineId { get; set; }
    public string? ProductionLineName { get; set; }
    public DateTime PurchaseDate { get; set; }
    public DateTime? WarrantyExpiry { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
