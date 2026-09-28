using LinearFactory.Application.Exceptions;
using LinearFactory.Domain.Enums;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Payments.Commands.RefundPayment;

public class RefundPaymentCommandHandler : IRequestHandler<RefundPaymentCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public RefundPaymentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(RefundPaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = await _context.Payments.FindAsync(new object[] { request.PaymentId }, cancellationToken)
            ?? throw new NotFoundException("Payment", request.PaymentId);

        var invoice = await _context.Invoices.FindAsync(new object[] { payment.InvoiceId }, cancellationToken);
        if (invoice != null)
        {
            invoice.PaidAmount -= payment.Amount;
            if (invoice.Status == InvoiceStatus.Paid)
                invoice.Status = InvoiceStatus.Sent;
        }

        payment.Status = PaymentStatus.Refunded;
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
