using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand(
    string Name,
    string SKU,
    string? Description,
    decimal UnitCost,
    decimal SellingPrice,
    int LeadTimeDays,
    int CategoryId
) : IRequest<ProductDto>;
