using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.PriceLists.Queries.GetActivePriceList;

public class GetActivePriceListQueryHandler : IRequestHandler<GetActivePriceListQuery, PriceListDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetActivePriceListQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PriceListDto?> Handle(GetActivePriceListQuery request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow;
        var priceList = await _context.PriceLists
            .Where(pl => pl.IsActive && pl.ValidFrom <= today && pl.ValidTo >= today)
            .FirstOrDefaultAsync(cancellationToken);
        return priceList == null ? null : _mapper.Map<PriceListDto>(priceList);
    }
}
