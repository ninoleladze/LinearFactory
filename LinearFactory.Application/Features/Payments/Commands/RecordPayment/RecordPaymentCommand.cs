using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Enums;
using MediatR;

namespace LinearFactory.Application.Features.Payments.Commands.RecordPayment;

public record RecordPaymentCommand(
    int InvoiceId,
    decimal Amount,
    DateTime PaymentDate,
    PaymentMethod Method,
    string? TransactionReference,
    string? Notes
) : IRequest<PaymentDto>;
