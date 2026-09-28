namespace LinearFactory.Application.DTOs;

public class InvoiceDetailDto : InvoiceDto
{
    public List<InvoiceItemDto> Items { get; set; } = new();
}
