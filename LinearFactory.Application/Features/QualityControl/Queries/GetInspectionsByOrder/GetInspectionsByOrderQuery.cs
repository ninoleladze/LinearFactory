using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.QualityControl.Queries.GetInspectionsByOrder;

public record GetInspectionsByOrderQuery(int ProductionOrderId) : IRequest<List<QualityInspectionDto>>;
