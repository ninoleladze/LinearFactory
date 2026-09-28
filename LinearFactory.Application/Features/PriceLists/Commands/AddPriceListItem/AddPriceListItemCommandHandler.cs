using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Entities;

using MediatR;

namespace LinearFactory.Application.Features.PriceLists.Commands.AddPriceListItem;

public class AddPriceListItemCommandHandler : IRequestHandler<AddPriceListItemCommand, PriceListItemDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public AddPriceListItemCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PriceListItemDto> Handle(AddPriceListItemCommand request, CancellationToken cancellationToken)
    {
        var item = new PriceListItem
        {
            PriceListId = request.PriceListId,
            ProductId = request.ProductId,
            Price = request.Price,
            MinQuantity = request.MinQuantity,
            Discount = request.Discount
        };
        _context.PriceListItems.Add(item);
        await _context.SaveChangesAsync(cancellationToken);
        await _context.Entry(item).Reference(i => i.PriceList).LoadAsync(cancellationToken);
        await _context.Entry(item).Reference(i => i.Product).LoadAsync(cancellationToken);
        return _mapper.Map<PriceListItemDto>(item);
    }
}
