using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Maintenance.Queries.GetUpcomingMaintenance;

public class GetUpcomingMaintenanceQueryHandler : IRequestHandler<GetUpcomingMaintenanceQuery, List<MaintenanceScheduleDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetUpcomingMaintenanceQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<MaintenanceScheduleDto>> Handle(GetUpcomingMaintenanceQuery request, CancellationToken cancellationToken)
    {
        var cutoff = DateTime.UtcNow.AddDays(request.WithinDays);
        var schedules = await _context.MaintenanceSchedules
            .Include(s => s.Machine)
            .Where(s => s.NextServiceDate <= cutoff)
            .OrderBy(s => s.NextServiceDate)
            .ToListAsync(cancellationToken);
        return _mapper.Map<List<MaintenanceScheduleDto>>(schedules);
    }
}
