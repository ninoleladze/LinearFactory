using MediatR;

namespace LinearFactory.Application.Features.Machines.Commands.UpdateMachine;

public record UpdateMachineCommand(
    int Id,
    string Name,
    string SerialNumber,
    int MachineTypeId,
    int ProductionLineId,
    DateTime PurchaseDate,
    DateTime? WarrantyExpiry
) : IRequest<Unit>;
