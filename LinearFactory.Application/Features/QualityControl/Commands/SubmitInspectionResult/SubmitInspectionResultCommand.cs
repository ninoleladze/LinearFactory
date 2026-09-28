using LinearFactory.Domain.Enums;
using MediatR;

namespace LinearFactory.Application.Features.QualityControl.Commands.SubmitInspectionResult;

public record SubmitInspectionResultCommand(int InspectionId, InspectionResult Result, string? Notes) : IRequest<Unit>;
