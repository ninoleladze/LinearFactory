using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Payments.Queries.GetPaymentHistory;

public record GetPaymentHistoryQuery(DateTime From, DateTime To) : IRequest<List<PaymentDto>>;
