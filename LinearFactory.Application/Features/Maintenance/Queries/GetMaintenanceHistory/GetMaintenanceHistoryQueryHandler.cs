using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Maintenance.Queries.GetMaintenanceHistory;

public class GetMaintenanceHistoryQueryHandler : IRequestHandler<GetMaintenanceHistoryQuery, List<MaintenanceRecordDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetMaintenanceHistoryQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<MaintenanceRecordDto>> Handle(GetMaintenanceHistoryQuery request, CancellationToken cancellationToken)
    {
        var records = await _context.MaintenanceRecords
            .Include(r => r.Machine)
            .Include(r => r.PerformedBy)
            .Where(r => r.MachineId == request.MachineId)
            .OrderByDescending(r => r.PerformedDate)
            .ToListAsync(cancellationToken);
        return _mapper.Map<List<MaintenanceRecordDto>>(records);
    }
}
