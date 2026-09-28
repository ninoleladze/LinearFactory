using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.PriceLists.Commands.CreatePriceList;

public record CreatePriceListCommand(
    string Name,
    string Currency,
    DateTime ValidFrom,
    DateTime ValidTo,
    bool IsActive
) : IRequest<PriceListDto>;
