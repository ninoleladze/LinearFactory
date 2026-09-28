using MediatR;

namespace LinearFactory.Application.Features.ProductionOrders.Commands.UpdateProductionOrder;

public record UpdateProductionOrderCommand(
    int Id,
    int Quantity,
    int Priority,
    DateTime StartDate,
    DateTime DueDate,
    int AssignedEmployeeId
) : IRequest<Unit>;
