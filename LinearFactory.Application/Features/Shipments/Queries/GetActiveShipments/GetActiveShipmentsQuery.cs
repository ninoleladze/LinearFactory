using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Shipments.Queries.GetActiveShipments;

public record GetActiveShipmentsQuery : IRequest<List<ShipmentDto>>;
