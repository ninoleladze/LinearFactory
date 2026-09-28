using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Application.Exceptions;
using LinearFactory.Domain.Entities;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Shipments.Commands.CreateShipment;

public class CreateShipmentCommandHandler : IRequestHandler<CreateShipmentCommand, ShipmentDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateShipmentCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ShipmentDto> Handle(CreateShipmentCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.SalesOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == request.SalesOrderId, cancellationToken)
            ?? throw new NotFoundException("SalesOrder", request.SalesOrderId);

        var shipmentItems = order.Items.Select(i => new ShipmentItem
        {
            SalesOrderItemId = i.Id,
            Quantity = i.Quantity
        }).ToList();

        var shipment = new Shipment
        {
            SalesOrderId = request.SalesOrderId,
            ShippingAddressId = request.ShippingAddressId,
            TrackingNumber = request.TrackingNumber,
            EstimatedDeliveryDate = request.EstimatedDeliveryDate,
            Notes = request.Notes,
            Items = shipmentItems
        };

        _context.Shipments.Add(shipment);
        await _context.SaveChangesAsync(cancellationToken);
        await _context.Entry(shipment).Reference(s => s.SalesOrder).LoadAsync(cancellationToken);
        return _mapper.Map<ShipmentDto>(shipment);
    }
}
