using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.ProductionOrders.Commands.CreateProductionOrder;

public record CreateProductionOrderCommand(
    int ProductId,
    int Quantity,
    int Priority,
    DateTime StartDate,
    DateTime DueDate,
    int AssignedEmployeeId,
    int ProductionLineId
) : IRequest<ProductionOrderDto>;
