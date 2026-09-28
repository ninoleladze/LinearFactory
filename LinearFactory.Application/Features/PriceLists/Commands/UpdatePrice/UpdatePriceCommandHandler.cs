using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.PriceLists.Commands.UpdatePrice;

public class UpdatePriceCommandHandler : IRequestHandler<UpdatePriceCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdatePriceCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdatePriceCommand request, CancellationToken cancellationToken)
    {
        var item = await _context.PriceListItems.FindAsync(new object[] { request.PriceListItemId }, cancellationToken)
            ?? throw new NotFoundException("PriceListItem", request.PriceListItemId);

        item.Price = request.Price;
        item.Discount = request.Discount;
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
