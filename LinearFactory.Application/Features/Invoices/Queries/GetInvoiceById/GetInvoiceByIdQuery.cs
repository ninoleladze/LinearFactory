using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Invoices.Queries.GetInvoiceById;

public record GetInvoiceByIdQuery(int Id) : IRequest<InvoiceDetailDto>;
