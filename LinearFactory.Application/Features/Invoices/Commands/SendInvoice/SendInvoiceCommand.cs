using MediatR;

namespace LinearFactory.Application.Features.Invoices.Commands.SendInvoice;

public record SendInvoiceCommand(int InvoiceId) : IRequest<Unit>;
