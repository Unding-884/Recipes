using Api.Dtos.Steps;
using FluentValidation;

namespace Api.Modules.Validators;

public class UpdateStepDtoValidator : AbstractValidator<UpdateStepDto>
{
    public UpdateStepDtoValidator()
    {
        RuleFor(x => x.RecipeId)
            .NotEmpty()
            .WithMessage("Recipe ID is required.");

        RuleFor(x => x.StepNumber)
            .GreaterThan(0)
            .WithMessage("Step number must be greater than 0.");

        RuleFor(x => x.Instruction)
            .NotEmpty()
            .WithMessage("Instruction is required.")
            .MinimumLength(5)
            .WithMessage("Instruction must be at least 5 characters long.");
    }
}