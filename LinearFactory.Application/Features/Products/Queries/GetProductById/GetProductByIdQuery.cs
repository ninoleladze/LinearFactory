using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Products.Queries.GetProductById;

public record GetProductByIdQuery(int Id) : IRequest<ProductDto>;
