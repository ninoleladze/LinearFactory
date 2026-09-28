using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Warehouses.Commands.CreateWarehouse;

public record CreateWarehouseCommand(string Name, string Location, int TotalCapacity, int? ManagerId) : IRequest<WarehouseDto>;
