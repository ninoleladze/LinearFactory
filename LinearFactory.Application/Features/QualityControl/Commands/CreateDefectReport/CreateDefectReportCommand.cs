using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Enums;
using MediatR;

namespace LinearFactory.Application.Features.QualityControl.Commands.CreateDefectReport;

public record CreateDefectReportCommand(
    int InspectionId,
    DefectSeverity Severity,
    string Description,
    string? RootCause,
    string? CorrectiveAction
) : IRequest<DefectReportDto>;
