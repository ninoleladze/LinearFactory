using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.PriceLists.Queries.GetProductPrice;

public class GetProductPriceQueryHandler : IRequestHandler<GetProductPriceQuery, decimal>
{
    private readonly IApplicationDbContext _context;

    public GetProductPriceQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<decimal> Handle(GetProductPriceQuery request, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FindAsync(new object[] { request.ProductId }, cancellationToken)
            ?? throw new NotFoundException("Product", request.ProductId);

        var today = DateTime.UtcNow;
        var priceListItem = await _context.PriceListItems
            .Include(i => i.PriceList)
            .Where(i => i.ProductId == request.ProductId
                && i.MinQuantity <= request.Quantity
                && i.PriceList.IsActive
                && i.PriceList.ValidFrom <= today
                && i.PriceList.ValidTo >= today)
            .OrderByDescending(i => i.MinQuantity)
            .FirstOrDefaultAsync(cancellationToken);

        if (priceListItem != null)
            return priceListItem.Price * (1 - priceListItem.Discount / 100);

        return product.SellingPrice;
    }
}
