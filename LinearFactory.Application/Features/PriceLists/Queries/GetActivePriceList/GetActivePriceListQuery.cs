using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.PriceLists.Queries.GetActivePriceList;

public record GetActivePriceListQuery : IRequest<PriceListDto?>;
