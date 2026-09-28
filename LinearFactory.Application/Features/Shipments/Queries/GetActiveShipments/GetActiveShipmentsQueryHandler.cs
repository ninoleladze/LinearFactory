using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Enums;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Shipments.Queries.GetActiveShipments;

public class GetActiveShipmentsQueryHandler : IRequestHandler<GetActiveShipmentsQuery, List<ShipmentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetActiveShipmentsQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<ShipmentDto>> Handle(GetActiveShipmentsQuery request, CancellationToken cancellationToken)
    {
        var shipments = await _context.Shipments
            .Include(s => s.SalesOrder)
            .Where(s => s.Status != ShipmentStatus.Delivered)
            .ToListAsync(cancellationToken);
        return _mapper.Map<List<ShipmentDto>>(shipments);
    }
}
