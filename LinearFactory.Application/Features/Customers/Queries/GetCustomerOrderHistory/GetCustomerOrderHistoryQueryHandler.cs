using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Customers.Queries.GetCustomerOrderHistory;

public class GetCustomerOrderHistoryQueryHandler : IRequestHandler<GetCustomerOrderHistoryQuery, List<SalesOrderDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetCustomerOrderHistoryQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<SalesOrderDto>> Handle(GetCustomerOrderHistoryQuery request, CancellationToken cancellationToken)
    {
        var orders = await _context.SalesOrders
            .Include(o => o.Customer)
            .Where(o => o.CustomerId == request.CustomerId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync(cancellationToken);
        return _mapper.Map<List<SalesOrderDto>>(orders);
    }
}
