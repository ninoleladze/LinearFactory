using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Entities;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.QualityControl.Commands.CreateInspection;

public class CreateInspectionCommandHandler : IRequestHandler<CreateInspectionCommand, QualityInspectionDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateInspectionCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<QualityInspectionDto> Handle(CreateInspectionCommand request, CancellationToken cancellationToken)
    {
        var inspection = new QualityInspection
        {
            ProductionOrderId = request.ProductionOrderId,
            InspectorId = request.InspectorId,
            InspectionDate = request.InspectionDate,
            Result = request.Result,
            Notes = request.Notes
        };
        _context.QualityInspections.Add(inspection);
        await _context.SaveChangesAsync(cancellationToken);
        await _context.Entry(inspection).Reference(i => i.Inspector).LoadAsync(cancellationToken);
        await _context.Entry(inspection).Reference(i => i.ProductionOrder).Query()
            .Include(o => o.Product).LoadAsync(cancellationToken);
        return _mapper.Map<QualityInspectionDto>(inspection);
    }
}
