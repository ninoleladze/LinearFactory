using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Payments.Queries.GetPaymentsByInvoice;

public record GetPaymentsByInvoiceQuery(int InvoiceId) : IRequest<List<PaymentDto>>;
