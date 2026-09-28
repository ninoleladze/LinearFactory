using MediatR;

namespace LinearFactory.Application.Features.Products.Commands.UpdateProduct;

public record UpdateProductCommand(
    int Id,
    string Name,
    string SKU,
    string? Description,
    decimal UnitCost,
    decimal SellingPrice,
    int LeadTimeDays,
    int CategoryId,
    bool IsActive
) : IRequest<Unit>;
