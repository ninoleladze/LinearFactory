using LinearFactory.Domain.Entities;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Employees.Commands.AssignCertification;

public class AssignCertificationCommandHandler : IRequestHandler<AssignCertificationCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public AssignCertificationCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(AssignCertificationCommand request, CancellationToken cancellationToken)
    {
        var ec = new EmployeeCertification
        {
            EmployeeId = request.EmployeeId,
            CertificationId = request.CertificationId,
            ObtainedDate = request.ObtainedDate,
            ExpiryDate = request.ExpiryDate,
            CertificateNumber = request.CertificateNumber
        };
        _context.EmployeeCertifications.Add(ec);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
