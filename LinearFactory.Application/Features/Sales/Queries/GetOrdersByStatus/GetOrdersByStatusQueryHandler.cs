using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Sales.Queries.GetOrdersByStatus;

public class GetSalesOrdersByStatusQueryHandler : IRequestHandler<GetSalesOrdersByStatusQuery, List<SalesOrderDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetSalesOrdersByStatusQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<SalesOrderDto>> Handle(GetSalesOrdersByStatusQuery request, CancellationToken cancellationToken)
    {
        var orders = await _context.SalesOrders
            .Include(o => o.Customer)
            .Where(o => o.Status == request.Status)
            .ToListAsync(cancellationToken);
        return _mapper.Map<List<SalesOrderDto>>(orders);
    }
}
