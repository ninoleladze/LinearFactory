using LinearFactory.Application.DTOs.Dashboard;
using MediatR;

namespace LinearFactory.Application.Features.Sales.Queries.GetSalesReport;

public record GetSalesReportQuery(string Period) : IRequest<SalesSummaryDto>;
