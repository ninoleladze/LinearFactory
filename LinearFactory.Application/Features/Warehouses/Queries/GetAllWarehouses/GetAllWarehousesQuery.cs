using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Warehouses.Queries.GetAllWarehouses;

public record GetAllWarehousesQuery : IRequest<List<WarehouseDto>>;
