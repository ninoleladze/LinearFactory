using LinearFactory.Application.DTOs.Dashboard;
using MediatR;

namespace LinearFactory.Application.Features.Dashboard.Queries.GetSalesSummary;

public record GetSalesSummaryQuery : IRequest<SalesSummaryDto>;
