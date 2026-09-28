using MediatR;

namespace LinearFactory.Application.Features.Invoices.Commands.MarkAsPaid;

public record MarkAsPaidCommand(int InvoiceId, decimal PaidAmount) : IRequest<Unit>;
