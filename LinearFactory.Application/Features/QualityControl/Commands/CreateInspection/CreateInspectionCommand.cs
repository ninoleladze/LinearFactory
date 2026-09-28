using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Enums;
using MediatR;

namespace LinearFactory.Application.Features.QualityControl.Commands.CreateInspection;

public record CreateInspectionCommand(
    int ProductionOrderId,
    int InspectorId,
    DateTime InspectionDate,
    InspectionResult Result,
    string? Notes
) : IRequest<QualityInspectionDto>;
