using LinearFactory.Application.DTOs;
using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Products.Queries.GetBomTree;

public class GetBomTreeQueryHandler : IRequestHandler<GetBomTreeQuery, BomTreeDto>
{
    private readonly IApplicationDbContext _context;

    public GetBomTreeQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<BomTreeDto> Handle(GetBomTreeQuery request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken)
            ?? throw new NotFoundException("Product", request.ProductId);

        return await BuildTree(request.ProductId, 1m, "pcs", cancellationToken);
    }

    private async Task<BomTreeDto> BuildTree(int productId, decimal quantity, string uom, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);

        var node = new BomTreeDto
        {
            ProductId = productId,
            ProductName = product?.Name ?? string.Empty,
            Quantity = quantity,
            UnitOfMeasure = uom
        };

        var children = await _context.BomItems
            .Where(b => b.ParentProductId == productId)
            .Include(b => b.ChildProduct)
            .ToListAsync(cancellationToken);

        foreach (var child in children)
        {
            node.Children.Add(await BuildTree(child.ChildProductId, child.Quantity, child.UnitOfMeasure, cancellationToken));
        }

        return node;
    }
}
