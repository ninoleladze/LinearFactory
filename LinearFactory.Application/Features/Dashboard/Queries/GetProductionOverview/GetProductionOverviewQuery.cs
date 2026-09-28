using LinearFactory.Application.DTOs.Dashboard;
using MediatR;

namespace LinearFactory.Application.Features.Dashboard.Queries.GetProductionOverview;

public record GetProductionOverviewQuery : IRequest<ProductionOverviewDto>;
