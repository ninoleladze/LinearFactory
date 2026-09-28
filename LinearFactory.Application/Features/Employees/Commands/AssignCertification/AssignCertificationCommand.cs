using MediatR;

namespace LinearFactory.Application.Features.Employees.Commands.AssignCertification;

public record AssignCertificationCommand(
    int EmployeeId,
    int CertificationId,
    DateTime ObtainedDate,
    DateTime ExpiryDate,
    string? CertificateNumber
) : IRequest<Unit>;
