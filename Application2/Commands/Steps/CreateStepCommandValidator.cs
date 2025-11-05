using FluentValidation;

namespace Application.Commands.Steps;

public class CreateStepCommandValidator : AbstractValidator<CreateStepCommand>
{
    public CreateStepCommandValidator()
    {
        RuleFor(x => x.Instruction).NotEmpty().MinimumLength(5).MaximumLength(2000);
        RuleFor(x => x.StepNumber).GreaterThan(0).WithMessage("Step number must be greater than 0.");
        RuleFor(x => x.RecipeId).NotEmpty();
    }
}