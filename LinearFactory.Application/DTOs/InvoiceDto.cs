using LinearFactory.Domain.Enums;

namespace LinearFactory.Application.DTOs;

public class InvoiceDto
{
    public int Id { get; set; }
    public int SalesOrderId { get; set; }
    public string? OrderNumber { get; set; }
    public int CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public InvoiceStatus Status { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
