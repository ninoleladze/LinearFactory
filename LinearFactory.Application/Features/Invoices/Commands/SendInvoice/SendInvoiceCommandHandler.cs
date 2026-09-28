using LinearFactory.Application.Exceptions;
using LinearFactory.Application.Interfaces;
using LinearFactory.Domain.Enums;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Invoices.Commands.SendInvoice;

public class SendInvoiceCommandHandler : IRequestHandler<SendInvoiceCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IEmailService _emailService;

    public SendInvoiceCommandHandler(IApplicationDbContext context, IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    public async Task<Unit> Handle(SendInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Customer)
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId, cancellationToken)
            ?? throw new NotFoundException("Invoice", request.InvoiceId);

        await _emailService.SendEmailAsync(
            invoice.Customer.Email,
            $"Invoice {invoice.InvoiceNumber}",
            $"<p>Dear {invoice.Customer.ContactPerson},</p><p>Please find your invoice {invoice.InvoiceNumber} for {invoice.TotalAmount:C}. Due date: {invoice.DueDate:d}.</p>"
        );

        invoice.Status = InvoiceStatus.Sent;
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
