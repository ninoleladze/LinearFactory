using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Entities;

using MediatR;

namespace LinearFactory.Application.Features.ProductionOrders.Commands.CreateProductionOrder;

public class CreateProductionOrderCommandHandler : IRequestHandler<CreateProductionOrderCommand, ProductionOrderDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateProductionOrderCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ProductionOrderDto> Handle(CreateProductionOrderCommand request, CancellationToken cancellationToken)
    {
        var order = new ProductionOrder
        {
            ProductId = request.ProductId,
            Quantity = request.Quantity,
            Priority = request.Priority,
            StartDate = request.StartDate,
            DueDate = request.DueDate,
            AssignedEmployeeId = request.AssignedEmployeeId,
            ProductionLineId = request.ProductionLineId
        };
        _context.ProductionOrders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);
        await _context.Entry(order).Reference(o => o.Product).LoadAsync(cancellationToken);
        await _context.Entry(order).Reference(o => o.AssignedEmployee).LoadAsync(cancellationToken);
        await _context.Entry(order).Reference(o => o.ProductionLine).LoadAsync(cancellationToken);
        return _mapper.Map<ProductionOrderDto>(order);
    }
}
