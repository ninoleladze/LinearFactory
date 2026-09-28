using MediatR;

namespace LinearFactory.Application.Features.PriceLists.Commands.UpdatePriceList;

public record UpdatePriceListCommand(int Id, string Name, string Currency, DateTime ValidFrom, DateTime ValidTo, bool IsActive) : IRequest<Unit>;
