using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Machines.Queries.GetMachineTelemetry;

public class GetMachineTelemetryQueryHandler : IRequestHandler<GetMachineTelemetryQuery, List<MachineTelemetryDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetMachineTelemetryQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<MachineTelemetryDto>> Handle(GetMachineTelemetryQuery request, CancellationToken cancellationToken)
    {
        var query = _context.MachineTelemetries
            .Include(t => t.Machine)
            .Where(t => t.MachineId == request.MachineId);

        if (request.From.HasValue) query = query.Where(t => t.Timestamp >= request.From.Value);
        if (request.To.HasValue) query = query.Where(t => t.Timestamp <= request.To.Value);

        var items = await query.OrderByDescending(t => t.Timestamp).ToListAsync(cancellationToken);
        return _mapper.Map<List<MachineTelemetryDto>>(items);
    }
}
