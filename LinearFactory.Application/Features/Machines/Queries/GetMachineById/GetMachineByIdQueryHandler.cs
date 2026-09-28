using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Application.Exceptions;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Machines.Queries.GetMachineById;

public class GetMachineByIdQueryHandler : IRequestHandler<GetMachineByIdQuery, MachineDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetMachineByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<MachineDto> Handle(GetMachineByIdQuery request, CancellationToken cancellationToken)
    {
        var machine = await _context.Machines
            .Include(m => m.MachineType)
            .Include(m => m.ProductionLine)
            .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("Machine", request.Id);
        return _mapper.Map<MachineDto>(machine);
    }
}
