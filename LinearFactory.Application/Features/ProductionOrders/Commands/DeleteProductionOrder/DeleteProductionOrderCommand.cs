using MediatR;

namespace LinearFactory.Application.Features.ProductionOrders.Commands.DeleteProductionOrder;

public record DeleteProductionOrderCommand(int Id) : IRequest<Unit>;
