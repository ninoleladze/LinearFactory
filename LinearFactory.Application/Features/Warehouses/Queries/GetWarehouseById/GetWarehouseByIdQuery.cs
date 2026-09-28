using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Warehouses.Queries.GetWarehouseById;

public record GetWarehouseByIdQuery(int Id) : IRequest<WarehouseDetailDto>;
