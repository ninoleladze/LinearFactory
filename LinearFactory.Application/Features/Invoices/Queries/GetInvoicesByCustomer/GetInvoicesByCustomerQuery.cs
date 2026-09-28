using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Invoices.Queries.GetInvoicesByCustomer;

public record GetInvoicesByCustomerQuery(int CustomerId) : IRequest<List<InvoiceDto>>;
