using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Entities;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Maintenance.Commands.ScheduleMaintenance;

public class ScheduleMaintenanceCommandHandler : IRequestHandler<ScheduleMaintenanceCommand, MaintenanceScheduleDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public ScheduleMaintenanceCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<MaintenanceScheduleDto> Handle(ScheduleMaintenanceCommand request, CancellationToken cancellationToken)
    {
        var existing = await _context.MaintenanceSchedules
            .FirstOrDefaultAsync(s => s.MachineId == request.MachineId, cancellationToken);

        if (existing != null)
        {
            existing.NextServiceDate = request.NextServiceDate;
            existing.IntervalDays = request.IntervalDays;
        }
        else
        {
            existing = new MaintenanceSchedule
            {
                MachineId = request.MachineId,
                NextServiceDate = request.NextServiceDate,
                IntervalDays = request.IntervalDays
            };
            _context.MaintenanceSchedules.Add(existing);
        }

        await _context.SaveChangesAsync(cancellationToken);
        await _context.Entry(existing).Reference(s => s.Machine).LoadAsync(cancellationToken);
        return _mapper.Map<MaintenanceScheduleDto>(existing);
    }
}
