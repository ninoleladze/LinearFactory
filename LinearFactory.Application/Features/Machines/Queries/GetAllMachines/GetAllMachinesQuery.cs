using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Machines.Queries.GetAllMachines;

public record GetAllMachinesQuery : IRequest<List<MachineDto>>;
