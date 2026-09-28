using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Entities;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Machines.Commands.CreateMachine;

public class CreateMachineCommandHandler : IRequestHandler<CreateMachineCommand, MachineDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateMachineCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<MachineDto> Handle(CreateMachineCommand request, CancellationToken cancellationToken)
    {
        var machine = new Machine
        {
            Name = request.Name,
            SerialNumber = request.SerialNumber,
            MachineTypeId = request.MachineTypeId,
            ProductionLineId = request.ProductionLineId,
            PurchaseDate = request.PurchaseDate,
            WarrantyExpiry = request.WarrantyExpiry
        };
        _context.Machines.Add(machine);
        await _context.SaveChangesAsync(cancellationToken);
        await _context.Entry(machine).Reference(m => m.MachineType).LoadAsync(cancellationToken);
        await _context.Entry(machine).Reference(m => m.ProductionLine).LoadAsync(cancellationToken);
        return _mapper.Map<MachineDto>(machine);
    }
}
