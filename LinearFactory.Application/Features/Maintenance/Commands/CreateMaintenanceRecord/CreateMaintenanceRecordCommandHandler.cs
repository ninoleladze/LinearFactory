using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Entities;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Maintenance.Commands.CreateMaintenanceRecord;

public class CreateMaintenanceRecordCommandHandler : IRequestHandler<CreateMaintenanceRecordCommand, MaintenanceRecordDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateMaintenanceRecordCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<MaintenanceRecordDto> Handle(CreateMaintenanceRecordCommand request, CancellationToken cancellationToken)
    {
        var record = new MaintenanceRecord
        {
            MachineId = request.MachineId,
            PerformedById = request.PerformedById,
            Type = request.Type,
            Description = request.Description,
            Cost = request.Cost,
            DowntimeHours = request.DowntimeHours,
            PerformedDate = request.PerformedDate
        };
        _context.MaintenanceRecords.Add(record);

        // Update schedule's LastServiceDate
        var schedule = await _context.MaintenanceSchedules
            .FirstOrDefaultAsync(s => s.MachineId == request.MachineId, cancellationToken);
        if (schedule != null)
        {
            schedule.LastServiceDate = request.PerformedDate;
            schedule.NextServiceDate = request.PerformedDate.AddDays(schedule.IntervalDays);
        }

        await _context.SaveChangesAsync(cancellationToken);
        await _context.Entry(record).Reference(r => r.Machine).LoadAsync(cancellationToken);
        await _context.Entry(record).Reference(r => r.PerformedBy).LoadAsync(cancellationToken);
        return _mapper.Map<MaintenanceRecordDto>(record);
    }
}
