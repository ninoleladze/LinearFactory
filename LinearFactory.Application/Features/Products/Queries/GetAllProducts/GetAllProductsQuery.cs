using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Products.Queries.GetAllProducts;

public record GetAllProductsQuery : IRequest<List<ProductDto>>;
