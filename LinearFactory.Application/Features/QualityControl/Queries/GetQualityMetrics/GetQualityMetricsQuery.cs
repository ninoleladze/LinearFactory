using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.QualityControl.Queries.GetQualityMetrics;

public record GetQualityMetricsQuery : IRequest<QualityMetricsDto>;
