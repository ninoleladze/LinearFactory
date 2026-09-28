using MediatR;

namespace LinearFactory.Application.Features.PriceLists.Queries.GetProductPrice;

public record GetProductPriceQuery(int ProductId, int Quantity) : IRequest<decimal>;
