using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.QualityControl.Queries.GetInspectionsByOrder;

public class GetInspectionsByOrderQueryHandler : IRequestHandler<GetInspectionsByOrderQuery, List<QualityInspectionDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetInspectionsByOrderQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<QualityInspectionDto>> Handle(GetInspectionsByOrderQuery request, CancellationToken cancellationToken)
    {
        var inspections = await _context.QualityInspections
            .Include(i => i.Inspector)
            .Include(i => i.ProductionOrder).ThenInclude(o => o.Product)
            .Where(i => i.ProductionOrderId == request.ProductionOrderId)
            .ToListAsync(cancellationToken);
        return _mapper.Map<List<QualityInspectionDto>>(inspections);
    }
}
