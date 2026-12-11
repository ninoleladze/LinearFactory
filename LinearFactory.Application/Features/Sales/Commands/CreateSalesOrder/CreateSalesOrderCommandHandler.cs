using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Application.Exceptions;
using LinearFactory.Domain.Entities;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Sales.Commands.CreateSalesOrder;

public class CreateSalesOrderCommandHandler : IRequestHandler<CreateSalesOrderCommand, SalesOrderDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateSalesOrderCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<SalesOrderDto> Handle(CreateSalesOrderCommand request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow;

        // Find active price list
        var priceList = await _context.PriceLists
            .Include(pl => pl.Items)
            .Where(pl => pl.IsActive && pl.ValidFrom <= today && pl.ValidTo >= today)
            .FirstOrDefaultAsync(cancellationToken);

        // Use the given shipping address, otherwise the customer's default (or first) one
        var shippingAddressId = request.ShippingAddressId
            ?? await _context.ShippingAddresses
                .Where(a => a.CustomerId == request.CustomerId)
                .OrderByDescending(a => a.IsDefault)
                .Select(a => (int?)a.Id)
                .FirstOrDefaultAsync(cancellationToken)
            ?? throw new BadRequestException("The customer has no shipping address.");

        var orderItems = new List<SalesOrderItem>();

        foreach (var itemReq in request.Items)
        {
            var product = await _context.Products.FindAsync(new object[] { itemReq.ProductId }, cancellationToken)
                ?? throw new NotFoundException("Product", itemReq.ProductId);

            decimal unitPrice = product.SellingPrice;

            if (priceList != null)
            {
                var plItem = priceList.Items.FirstOrDefault(i => i.ProductId == itemReq.ProductId && i.MinQuantity <= itemReq.Quantity);
                if (plItem != null)
                    unitPrice = plItem.Price * (1 - plItem.Discount / 100);
            }

            var lineTotal = itemReq.Quantity * unitPrice * (1 - itemReq.Discount / 100);

            orderItems.Add(new SalesOrderItem
            {
                ProductId = itemReq.ProductId,
                Quantity = itemReq.Quantity,
                UnitPrice = unitPrice,
                Discount = itemReq.Discount,
                LineTotal = lineTotal
            });
        }

        var subTotal = orderItems.Sum(i => i.LineTotal);
        var taxAmount = subTotal * 0.18m;
        var totalAmount = subTotal + taxAmount;

        var orderCount = await _context.SalesOrders.CountAsync(cancellationToken);
        var orderNumber = $"SO-{today.Year}-{(orderCount + 1):D4}";

        var order = new SalesOrder
        {
            CustomerId = request.CustomerId,
            ShippingAddressId = shippingAddressId,
            OrderDate = request.OrderDate ?? today,
            OrderNumber = orderNumber,
            Notes = request.Notes,
            SubTotal = subTotal,
            TaxAmount = taxAmount,
            TotalAmount = totalAmount,
            Items = orderItems
        };

        _context.SalesOrders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);
        await _context.Entry(order).Reference(o => o.Customer).LoadAsync(cancellationToken);
        return _mapper.Map<SalesOrderDto>(order);
    }
}
