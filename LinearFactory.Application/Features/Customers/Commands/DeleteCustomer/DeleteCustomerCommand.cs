using MediatR;

namespace LinearFactory.Application.Features.Customers.Commands.DeleteCustomer;

public record DeleteCustomerCommand(int Id) : IRequest<Unit>;
