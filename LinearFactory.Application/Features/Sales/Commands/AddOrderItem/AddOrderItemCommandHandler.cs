using LinearFactory.Application.Exceptions;
using LinearFactory.Domain.Entities;

using LinearFactory.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Sales.Commands.AddOrderItem;

public class AddOrderItemCommandHandler : IRequestHandler<AddOrderItemCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public AddOrderItemCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(AddOrderItemCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.SalesOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == request.SalesOrderId, cancellationToken)
            ?? throw new NotFoundException("SalesOrder", request.SalesOrderId);

        var product = await _context.Products.FindAsync(new object[] { request.ProductId }, cancellationToken)
            ?? throw new NotFoundException("Product", request.ProductId);

        var lineTotal = request.Quantity * product.SellingPrice * (1 - request.Discount / 100);

        order.Items.Add(new SalesOrderItem
        {
            SalesOrderId = request.SalesOrderId,
            ProductId = request.ProductId,
            Quantity = request.Quantity,
            UnitPrice = product.SellingPrice,
            Discount = request.Discount,
            LineTotal = lineTotal
        });

        order.SubTotal = order.Items.Sum(i => i.LineTotal);
        order.TaxAmount = order.SubTotal * 0.18m;
        order.TotalAmount = order.SubTotal + order.TaxAmount;

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
