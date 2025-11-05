using FluentValidation;

namespace Application.Commands.Steps;

public class UpdateStepCommandValidator : AbstractValidator<UpdateStepCommand>
{
    public UpdateStepCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.RecipeId).NotEmpty();
        RuleFor(x => x.StepNumber).GreaterThan(0).WithMessage("Step number must be greater than 0.");
        RuleFor(x => x.Instruction).NotEmpty().MinimumLength(5).MaximumLength(2000);
    }
}