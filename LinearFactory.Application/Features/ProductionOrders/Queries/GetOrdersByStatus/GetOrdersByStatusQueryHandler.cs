using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.ProductionOrders.Queries.GetOrdersByStatus;

public class GetOrdersByStatusQueryHandler : IRequestHandler<GetOrdersByStatusQuery, List<ProductionOrderDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetOrdersByStatusQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<ProductionOrderDto>> Handle(GetOrdersByStatusQuery request, CancellationToken cancellationToken)
    {
        var orders = await _context.ProductionOrders
            .Include(o => o.Product)
            .Include(o => o.AssignedEmployee)
            .Include(o => o.ProductionLine)
            .Where(o => o.Status == request.Status)
            .ToListAsync(cancellationToken);
        return _mapper.Map<List<ProductionOrderDto>>(orders);
    }
}
