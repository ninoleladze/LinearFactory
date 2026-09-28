namespace LinearFactory.Application.DTOs;

public class WarehouseDetailDto : WarehouseDto
{
    public List<WarehouseZoneDto> Zones { get; set; } = new();
}
