using MediatR;

namespace LinearFactory.Application.Features.Machines.Commands.DeleteMachine;

public record DeleteMachineCommand(int Id) : IRequest<Unit>;
