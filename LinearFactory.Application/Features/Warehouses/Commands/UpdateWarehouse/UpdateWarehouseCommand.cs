using MediatR;

namespace LinearFactory.Application.Features.Warehouses.Commands.UpdateWarehouse;

public record UpdateWarehouseCommand(int Id, string Name, string Location, int TotalCapacity, int? ManagerId) : IRequest<Unit>;
