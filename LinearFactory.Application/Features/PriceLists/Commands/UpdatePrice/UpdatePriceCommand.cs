using MediatR;

namespace LinearFactory.Application.Features.PriceLists.Commands.UpdatePrice;

public record UpdatePriceCommand(int PriceListItemId, decimal Price, decimal Discount) : IRequest<Unit>;
