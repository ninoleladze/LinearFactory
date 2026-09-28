using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Application.Exceptions;
using LinearFactory.Domain.Entities;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Invoices.Commands.GenerateInvoice;

public class GenerateInvoiceCommandHandler : IRequestHandler<GenerateInvoiceCommand, InvoiceDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GenerateInvoiceCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<InvoiceDto> Handle(GenerateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.SalesOrders
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == request.SalesOrderId, cancellationToken)
            ?? throw new NotFoundException("SalesOrder", request.SalesOrderId);

        var invoiceCount = await _context.Invoices.CountAsync(cancellationToken);
        var invoiceNumber = $"INV-{DateTime.UtcNow.Year}-{(invoiceCount + 1):D4}";

        var invoiceItems = order.Items.Select(i => new InvoiceItem
        {
            ProductId = i.ProductId,
            Description = i.Product?.Name ?? string.Empty,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            LineTotal = i.LineTotal
        }).ToList();

        var invoice = new Invoice
        {
            SalesOrderId = order.Id,
            CustomerId = order.CustomerId,
            InvoiceNumber = invoiceNumber,
            IssueDate = DateTime.UtcNow,
            DueDate = request.DueDate,
            SubTotal = order.SubTotal,
            TaxAmount = order.TaxAmount,
            TotalAmount = order.TotalAmount,
            Items = invoiceItems
        };

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync(cancellationToken);
        await _context.Entry(invoice).Reference(i => i.Customer).LoadAsync(cancellationToken);
        await _context.Entry(invoice).Reference(i => i.SalesOrder).LoadAsync(cancellationToken);
        return _mapper.Map<InvoiceDto>(invoice);
    }
}
