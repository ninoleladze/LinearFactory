using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Machines.Queries.GetMachineTelemetry;

public record GetMachineTelemetryQuery(int MachineId, DateTime? From, DateTime? To) : IRequest<List<MachineTelemetryDto>>;
