using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;

using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LinearFactory.Application.Features.Employees.Queries.GetEmployeeCertifications;

public class GetEmployeeCertificationsQueryHandler : IRequestHandler<GetEmployeeCertificationsQuery, List<EmployeeCertificationDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetEmployeeCertificationsQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<EmployeeCertificationDto>> Handle(GetEmployeeCertificationsQuery request, CancellationToken cancellationToken)
    {
        var certs = await _context.EmployeeCertifications
            .Include(ec => ec.Employee)
            .Include(ec => ec.Certification)
            .Where(ec => ec.EmployeeId == request.EmployeeId)
            .ToListAsync(cancellationToken);
        return _mapper.Map<List<EmployeeCertificationDto>>(certs);
    }
}
