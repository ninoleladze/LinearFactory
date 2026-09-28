using LinearFactory.Domain.Enums;

namespace LinearFactory.Application.DTOs;

public class ProductionOrderDetailDto : ProductionOrderDto
{
    public List<ProductionStepDto> Steps { get; set; } = new();
}
