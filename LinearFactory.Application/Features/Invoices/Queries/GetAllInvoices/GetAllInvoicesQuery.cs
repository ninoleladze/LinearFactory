using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Invoices.Queries.GetAllInvoices;

public record GetAllInvoicesQuery : IRequest<List<InvoiceDto>>;
