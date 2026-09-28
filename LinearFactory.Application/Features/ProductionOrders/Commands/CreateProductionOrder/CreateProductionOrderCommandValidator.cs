using FluentValidation;

namespace LinearFactory.Application.Features.ProductionOrders.Commands.CreateProductionOrder;

public class CreateProductionOrderCommandValidator : AbstractValidator<CreateProductionOrderCommand>
{
    public CreateProductionOrderCommandValidator()
    {
        RuleFor(x => x.ProductId).GreaterThan(0);
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.AssignedEmployeeId).GreaterThan(0);
        RuleFor(x => x.ProductionLineId).GreaterThan(0);
        RuleFor(x => x.DueDate).GreaterThan(x => x.StartDate);
    }
}
