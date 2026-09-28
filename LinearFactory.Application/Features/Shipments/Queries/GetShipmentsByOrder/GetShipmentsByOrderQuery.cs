using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Shipments.Queries.GetShipmentsByOrder;

public record GetShipmentsByOrderQuery(int SalesOrderId) : IRequest<List<ShipmentDto>>;
