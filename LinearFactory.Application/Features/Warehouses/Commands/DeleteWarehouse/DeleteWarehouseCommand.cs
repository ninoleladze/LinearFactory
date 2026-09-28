using MediatR;

namespace LinearFactory.Application.Features.Warehouses.Commands.DeleteWarehouse;

public record DeleteWarehouseCommand(int Id) : IRequest<Unit>;
