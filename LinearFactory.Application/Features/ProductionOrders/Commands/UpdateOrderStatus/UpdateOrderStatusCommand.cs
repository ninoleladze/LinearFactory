using LinearFactory.Domain.Enums;
using MediatR;

namespace LinearFactory.Application.Features.ProductionOrders.Commands.UpdateOrderStatus;

public record UpdateOrderStatusCommand(int Id, OrderStatus Status) : IRequest<Unit>;
