using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.QualityControl.Commands.SubmitInspectionResult;

public class SubmitInspectionResultCommandHandler : IRequestHandler<SubmitInspectionResultCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public SubmitInspectionResultCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(SubmitInspectionResultCommand request, CancellationToken cancellationToken)
    {
        var inspection = await _context.QualityInspections.FindAsync(new object[] { request.InspectionId }, cancellationToken)
            ?? throw new NotFoundException("QualityInspection", request.InspectionId);

        inspection.Result = request.Result;
        inspection.Notes = request.Notes;
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
