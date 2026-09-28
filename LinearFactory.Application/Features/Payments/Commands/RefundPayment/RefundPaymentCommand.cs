using MediatR;

namespace LinearFactory.Application.Features.Payments.Commands.RefundPayment;

public record RefundPaymentCommand(int PaymentId) : IRequest<Unit>;
