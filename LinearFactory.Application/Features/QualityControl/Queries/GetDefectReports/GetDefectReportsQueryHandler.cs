using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.QualityControl.Queries.GetDefectReports;

public class GetDefectReportsQueryHandler : IRequestHandler<GetDefectReportsQuery, List<DefectReportDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetDefectReportsQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<DefectReportDto>> Handle(GetDefectReportsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.DefectReports.AsQueryable();
        if (request.Severity.HasValue)
            query = query.Where(d => d.Severity == request.Severity.Value);

        var reports = await query.ToListAsync(cancellationToken);
        return _mapper.Map<List<DefectReportDto>>(reports);
    }
}
