using LinearFactory.Application.Exceptions;
using LinearFactory.Domain.Enums;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Invoices.Commands.CancelInvoice;

public class CancelInvoiceCommandHandler : IRequestHandler<CancelInvoiceCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public CancelInvoiceCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(CancelInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await _context.Invoices.FindAsync(new object[] { request.InvoiceId }, cancellationToken)
            ?? throw new NotFoundException("Invoice", request.InvoiceId);

        invoice.Status = InvoiceStatus.Cancelled;
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
