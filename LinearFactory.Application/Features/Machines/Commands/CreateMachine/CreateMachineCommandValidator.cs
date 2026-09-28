using FluentValidation;

namespace LinearFactory.Application.Features.Machines.Commands.CreateMachine;

public class CreateMachineCommandValidator : AbstractValidator<CreateMachineCommand>
{
    public CreateMachineCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.SerialNumber).NotEmpty().MaximumLength(100);
        RuleFor(x => x.MachineTypeId).GreaterThan(0);
        RuleFor(x => x.ProductionLineId).GreaterThan(0);
    }
}
