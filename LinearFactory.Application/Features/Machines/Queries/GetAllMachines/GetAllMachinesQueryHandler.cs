using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Machines.Queries.GetAllMachines;

public class GetAllMachinesQueryHandler : IRequestHandler<GetAllMachinesQuery, List<MachineDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetAllMachinesQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<MachineDto>> Handle(GetAllMachinesQuery request, CancellationToken cancellationToken)
    {
        var machines = await _context.Machines
            .Include(m => m.MachineType)
            .Include(m => m.ProductionLine)
            .ToListAsync(cancellationToken);
        return _mapper.Map<List<MachineDto>>(machines);
    }
}
