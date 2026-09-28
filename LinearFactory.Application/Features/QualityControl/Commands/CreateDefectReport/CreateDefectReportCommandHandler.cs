using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Entities;

using MediatR;

namespace LinearFactory.Application.Features.QualityControl.Commands.CreateDefectReport;

public class CreateDefectReportCommandHandler : IRequestHandler<CreateDefectReportCommand, DefectReportDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateDefectReportCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<DefectReportDto> Handle(CreateDefectReportCommand request, CancellationToken cancellationToken)
    {
        var report = new DefectReport
        {
            InspectionId = request.InspectionId,
            Severity = request.Severity,
            Description = request.Description,
            RootCause = request.RootCause,
            CorrectiveAction = request.CorrectiveAction
        };
        _context.DefectReports.Add(report);
        await _context.SaveChangesAsync(cancellationToken);
        return _mapper.Map<DefectReportDto>(report);
    }
}
