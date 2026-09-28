using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Invoices.Commands.GenerateInvoice;

public record GenerateInvoiceCommand(int SalesOrderId, DateTime DueDate) : IRequest<InvoiceDto>;
