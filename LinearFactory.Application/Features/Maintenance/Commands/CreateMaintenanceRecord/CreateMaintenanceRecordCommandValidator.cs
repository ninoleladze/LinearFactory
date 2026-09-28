using FluentValidation;

namespace LinearFactory.Application.Features.Maintenance.Commands.CreateMaintenanceRecord;

public class CreateMaintenanceRecordCommandValidator : AbstractValidator<CreateMaintenanceRecordCommand>
{
    public CreateMaintenanceRecordCommandValidator()
    {
        RuleFor(x => x.MachineId).GreaterThan(0);
        RuleFor(x => x.PerformedById).GreaterThan(0);
        RuleFor(x => x.Type).NotEmpty();
        RuleFor(x => x.Description).NotEmpty();
        RuleFor(x => x.Cost).GreaterThanOrEqualTo(0);
    }
}
