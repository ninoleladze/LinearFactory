using LinearFactory.Application.DTOs.Dashboard;
using MediatR;

namespace LinearFactory.Application.Features.Dashboard.Queries.GetMachineStatusSummary;

public record GetMachineStatusSummaryQuery : IRequest<MachineStatusSummaryDto>;
