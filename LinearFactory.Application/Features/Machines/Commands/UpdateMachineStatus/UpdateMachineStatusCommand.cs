using LinearFactory.Domain.Enums;
using MediatR;

namespace LinearFactory.Application.Features.Machines.Commands.UpdateMachineStatus;

public record UpdateMachineStatusCommand(int Id, MachineStatus Status) : IRequest<Unit>;
