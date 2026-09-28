using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Machines.Commands.CreateMachine;

public record CreateMachineCommand(
    string Name,
    string SerialNumber,
    int MachineTypeId,
    int ProductionLineId,
    DateTime PurchaseDate,
    DateTime? WarrantyExpiry
) : IRequest<MachineDto>;
