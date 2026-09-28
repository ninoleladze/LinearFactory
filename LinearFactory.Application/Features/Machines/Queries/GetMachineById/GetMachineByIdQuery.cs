using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Machines.Queries.GetMachineById;

public record GetMachineByIdQuery(int Id) : IRequest<MachineDto>;
