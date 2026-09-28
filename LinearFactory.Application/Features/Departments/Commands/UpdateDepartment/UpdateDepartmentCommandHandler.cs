using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Departments.Commands.UpdateDepartment;

public class UpdateDepartmentCommandHandler : IRequestHandler<UpdateDepartmentCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateDepartmentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var dept = await _context.Departments.FindAsync(new object[] { request.Id }, cancellationToken)
            ?? throw new NotFoundException("Department", request.Id);

        dept.Name = request.Name;
        dept.ManagerId = request.ManagerId;
        dept.Location = request.Location;
        dept.Budget = request.Budget;

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
