using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Shipments.Queries.GetShipmentsByOrder;

public class GetShipmentsByOrderQueryHandler : IRequestHandler<GetShipmentsByOrderQuery, List<ShipmentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetShipmentsByOrderQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<ShipmentDto>> Handle(GetShipmentsByOrderQuery request, CancellationToken cancellationToken)
    {
        var shipments = await _context.Shipments
            .Include(s => s.SalesOrder)
            .Where(s => s.SalesOrderId == request.SalesOrderId)
            .ToListAsync(cancellationToken);
        return _mapper.Map<List<ShipmentDto>>(shipments);
    }
}
