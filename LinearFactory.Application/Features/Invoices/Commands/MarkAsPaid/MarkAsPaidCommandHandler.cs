using LinearFactory.Application.Exceptions;
using LinearFactory.Domain.Enums;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Invoices.Commands.MarkAsPaid;

public class MarkAsPaidCommandHandler : IRequestHandler<MarkAsPaidCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public MarkAsPaidCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(MarkAsPaidCommand request, CancellationToken cancellationToken)
    {
        var invoice = await _context.Invoices.FindAsync(new object[] { request.InvoiceId }, cancellationToken)
            ?? throw new NotFoundException("Invoice", request.InvoiceId);

        invoice.PaidAmount = request.PaidAmount;
        if (invoice.PaidAmount >= invoice.TotalAmount)
            invoice.Status = InvoiceStatus.Paid;

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
