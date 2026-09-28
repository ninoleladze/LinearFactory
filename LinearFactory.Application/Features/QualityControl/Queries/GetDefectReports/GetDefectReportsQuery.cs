using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Enums;
using MediatR;

namespace LinearFactory.Application.Features.QualityControl.Queries.GetDefectReports;

public record GetDefectReportsQuery(DefectSeverity? Severity) : IRequest<List<DefectReportDto>>;
