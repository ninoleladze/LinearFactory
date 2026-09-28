using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Application.Exceptions;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.ProductionOrders.Queries.GetOrderById;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, ProductionOrderDetailDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetOrderByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ProductionOrderDetailDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _context.ProductionOrders
            .Include(o => o.Product)
            .Include(o => o.AssignedEmployee)
            .Include(o => o.ProductionLine)
            .Include(o => o.Steps).ThenInclude(s => s.Machine)
            .FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("ProductionOrder", request.Id);
        return _mapper.Map<ProductionOrderDetailDto>(order);
    }
}
