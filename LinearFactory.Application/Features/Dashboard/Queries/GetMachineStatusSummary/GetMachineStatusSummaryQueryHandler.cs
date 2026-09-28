using LinearFactory.Application.DTOs.Dashboard;
using LinearFactory.Domain.Enums;

using LinearFactory.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Dashboard.Queries.GetMachineStatusSummary;

public class GetMachineStatusSummaryQueryHandler : IRequestHandler<GetMachineStatusSummaryQuery, MachineStatusSummaryDto>
{
    private readonly IApplicationDbContext _context;

    public GetMachineStatusSummaryQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MachineStatusSummaryDto> Handle(GetMachineStatusSummaryQuery request, CancellationToken cancellationToken)
    {
        var machines = await _context.Machines.ToListAsync(cancellationToken);
        return new MachineStatusSummaryDto
        {
            TotalMachines = machines.Count,
            Idle = machines.Count(m => m.Status == MachineStatus.Idle),
            Running = machines.Count(m => m.Status == MachineStatus.Running),
            Maintenance = machines.Count(m => m.Status == MachineStatus.Maintenance),
            Offline = machines.Count(m => m.Status == MachineStatus.Offline)
        };
    }
}
