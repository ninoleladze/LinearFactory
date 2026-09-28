using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.ProductionOrders.Queries.GetAllOrders;

public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, List<ProductionOrderDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetAllOrdersQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<ProductionOrderDto>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _context.ProductionOrders
            .Include(o => o.Product)
            .Include(o => o.AssignedEmployee)
            .Include(o => o.ProductionLine)
            .ToListAsync(cancellationToken);
        return _mapper.Map<List<ProductionOrderDto>>(orders);
    }
}
