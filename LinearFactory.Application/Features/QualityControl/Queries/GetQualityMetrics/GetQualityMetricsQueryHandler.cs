using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Enums;

using LinearFactory.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.QualityControl.Queries.GetQualityMetrics;

public class GetQualityMetricsQueryHandler : IRequestHandler<GetQualityMetricsQuery, QualityMetricsDto>
{
    private readonly IApplicationDbContext _context;

    public GetQualityMetricsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<QualityMetricsDto> Handle(GetQualityMetricsQuery request, CancellationToken cancellationToken)
    {
        var inspections = await _context.QualityInspections.ToListAsync(cancellationToken);
        var defects = await _context.DefectReports.ToListAsync(cancellationToken);

        var total = inspections.Count;
        var passed = inspections.Count(i => i.Result == InspectionResult.Passed);
        var failed = inspections.Count(i => i.Result == InspectionResult.Failed);
        var review = inspections.Count(i => i.Result == InspectionResult.NeedsReview);

        return new QualityMetricsDto
        {
            TotalInspections = total,
            PassedCount = passed,
            FailedCount = failed,
            NeedsReviewCount = review,
            PassRate = total > 0 ? (double)passed / total * 100 : 0,
            TotalDefects = defects.Count,
            CriticalDefects = defects.Count(d => d.Severity == DefectSeverity.Critical),
            HighDefects = defects.Count(d => d.Severity == DefectSeverity.High),
            MediumDefects = defects.Count(d => d.Severity == DefectSeverity.Medium),
            LowDefects = defects.Count(d => d.Severity == DefectSeverity.Low),
            UnresolvedDefects = defects.Count(d => !d.IsResolved)
        };
    }
}
