using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Invoices.Queries.GetOverdueInvoices;

public record GetOverdueInvoicesQuery : IRequest<List<InvoiceDto>>;
