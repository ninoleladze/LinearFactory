using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Entities;

using MediatR;

namespace LinearFactory.Application.Features.Products.Commands.CreateProduct;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateProductCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.Name,
            SKU = request.SKU,
            Description = request.Description,
            UnitCost = request.UnitCost,
            SellingPrice = request.SellingPrice,
            LeadTimeDays = request.LeadTimeDays,
            CategoryId = request.CategoryId
        };
        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);
        await _context.Entry(product).Reference(p => p.Category).LoadAsync(cancellationToken);
        return _mapper.Map<ProductDto>(product);
    }
}
