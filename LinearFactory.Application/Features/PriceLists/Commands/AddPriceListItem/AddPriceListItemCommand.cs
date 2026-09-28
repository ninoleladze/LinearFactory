using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.PriceLists.Commands.AddPriceListItem;

public record AddPriceListItemCommand(int PriceListId, int ProductId, decimal Price, int MinQuantity, decimal Discount) : IRequest<PriceListItemDto>;
