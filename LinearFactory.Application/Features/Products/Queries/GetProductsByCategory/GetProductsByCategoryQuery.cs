using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Products.Queries.GetProductsByCategory;

public record GetProductsByCategoryQuery(int CategoryId) : IRequest<List<ProductDto>>;
