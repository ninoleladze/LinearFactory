using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.PriceLists.Commands.UpdatePriceList;

public class UpdatePriceListCommandHandler : IRequestHandler<UpdatePriceListCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdatePriceListCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdatePriceListCommand request, CancellationToken cancellationToken)
    {
        var priceList = await _context.PriceLists.FindAsync(new object[] { request.Id }, cancellationToken)
            ?? throw new NotFoundException("PriceList", request.Id);

        priceList.Name = request.Name;
        priceList.Currency = request.Currency;
        priceList.ValidFrom = request.ValidFrom;
        priceList.ValidTo = request.ValidTo;
        priceList.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
