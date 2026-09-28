using AutoMapper;
using LinearFactory.Application.Interfaces;
using LinearFactory.Application.DTOs;
using LinearFactory.Domain.Entities;

using MediatR;

namespace LinearFactory.Application.Features.Departments.Commands.CreateDepartment;

public class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, DepartmentDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateDepartmentCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<DepartmentDto> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var dept = new Department
        {
            Name = request.Name,
            ManagerId = request.ManagerId,
            Location = request.Location,
            Budget = request.Budget
        };
        _context.Departments.Add(dept);
        await _context.SaveChangesAsync(cancellationToken);
        if (dept.ManagerId.HasValue)
            await _context.Entry(dept).Reference(d => d.Manager).LoadAsync(cancellationToken);
        return _mapper.Map<DepartmentDto>(dept);
    }
}
