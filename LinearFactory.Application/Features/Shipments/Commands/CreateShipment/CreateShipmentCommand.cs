using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Shipments.Commands.CreateShipment;

public record CreateShipmentCommand(
    int SalesOrderId,
    int ShippingAddressId,
    string? TrackingNumber,
    DateTime? EstimatedDeliveryDate,
    string? Notes
) : IRequest<ShipmentDto>;
