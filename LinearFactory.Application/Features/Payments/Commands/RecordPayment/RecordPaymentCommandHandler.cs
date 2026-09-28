using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Application.Exceptions;
using LinearFactory.Domain.Entities;
using LinearFactory.Domain.Enums;

using MediatR;

namespace LinearFactory.Application.Features.Payments.Commands.RecordPayment;

public class RecordPaymentCommandHandler : IRequestHandler<RecordPaymentCommand, PaymentDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public RecordPaymentCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaymentDto> Handle(RecordPaymentCommand request, CancellationToken cancellationToken)
    {
        var invoice = await _context.Invoices.FindAsync(new object[] { request.InvoiceId }, cancellationToken)
            ?? throw new NotFoundException("Invoice", request.InvoiceId);

        var payment = new Payment
        {
            InvoiceId = request.InvoiceId,
            Amount = request.Amount,
            PaymentDate = request.PaymentDate,
            Method = request.Method,
            Status = PaymentStatus.Completed,
            TransactionReference = request.TransactionReference,
            Notes = request.Notes
        };
        _context.Payments.Add(payment);

        invoice.PaidAmount += request.Amount;
        if (invoice.PaidAmount >= invoice.TotalAmount)
            invoice.Status = InvoiceStatus.Paid;

        await _context.SaveChangesAsync(cancellationToken);
        await _context.Entry(payment).Reference(p => p.Invoice).LoadAsync(cancellationToken);
        return _mapper.Map<PaymentDto>(payment);
    }
}
