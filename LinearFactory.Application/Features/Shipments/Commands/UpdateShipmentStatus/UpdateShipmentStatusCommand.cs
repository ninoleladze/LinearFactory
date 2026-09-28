using LinearFactory.Domain.Enums;
using MediatR;

namespace LinearFactory.Application.Features.Shipments.Commands.UpdateShipmentStatus;

public record UpdateShipmentStatusCommand(int ShipmentId, ShipmentStatus Status) : IRequest<Unit>;
