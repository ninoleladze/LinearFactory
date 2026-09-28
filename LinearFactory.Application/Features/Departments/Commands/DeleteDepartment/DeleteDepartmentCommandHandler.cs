using LinearFactory.Application.Exceptions;

using LinearFactory.Application.Interfaces;
using MediatR;

namespace LinearFactory.Application.Features.Departments.Commands.DeleteDepartment;

public class DeleteDepartmentCommandHandler : IRequestHandler<DeleteDepartmentCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public DeleteDepartmentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
    {
        var dept = await _context.Departments.FindAsync(new object[] { request.Id }, cancellationToken)
            ?? throw new NotFoundException("Department", request.Id);

        _context.Departments.Remove(dept);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
