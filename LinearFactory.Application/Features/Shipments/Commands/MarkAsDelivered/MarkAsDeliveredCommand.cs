using MediatR;

namespace LinearFactory.Application.Features.Shipments.Commands.MarkAsDelivered;

public record MarkAsDeliveredCommand(int ShipmentId) : IRequest<Unit>;
