namespace LinearFactory.Application.DTOs;

public class SalesOrderDetailDto : SalesOrderDto
{
    public List<SalesOrderItemDto> Items { get; set; } = new();
}
