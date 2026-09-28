using MediatR;

namespace LinearFactory.Application.Features.Invoices.Commands.CancelInvoice;

public record CancelInvoiceCommand(int InvoiceId) : IRequest<Unit>;
