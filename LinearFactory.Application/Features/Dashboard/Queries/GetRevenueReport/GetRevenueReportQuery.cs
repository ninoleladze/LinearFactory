using LinearFactory.Application.DTOs.Dashboard;
using MediatR;

namespace LinearFactory.Application.Features.Dashboard.Queries.GetRevenueReport;

public record GetRevenueReportQuery(string Period) : IRequest<RevenueReportDto>;
