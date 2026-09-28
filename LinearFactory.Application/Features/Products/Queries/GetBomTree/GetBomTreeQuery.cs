using LinearFactory.Application.DTOs;
using MediatR;

namespace LinearFactory.Application.Features.Products.Queries.GetBomTree;

public record GetBomTreeQuery(int ProductId) : IRequest<BomTreeDto>;
