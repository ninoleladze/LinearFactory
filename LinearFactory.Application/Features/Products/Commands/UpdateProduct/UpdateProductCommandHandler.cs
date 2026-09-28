using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Products.Commands.UpdateProduct;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FindAsync(new object[] { request.Id }, cancellationToken)
            ?? throw new NotFoundException("Product", request.Id);

        product.Name = request.Name;
        product.SKU = request.SKU;
        product.Description = request.Description;
        product.UnitCost = request.UnitCost;
        product.SellingPrice = request.SellingPrice;
        product.LeadTimeDays = request.LeadTimeDays;
        product.CategoryId = request.CategoryId;
        product.IsActive = request.IsActive;
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
