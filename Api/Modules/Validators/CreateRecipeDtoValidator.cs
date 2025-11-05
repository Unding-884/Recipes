using Api.Dtos.Recipes;
using FluentValidation;

namespace Api.Modules.Validators;

public class CreateRecipeDtoValidator : AbstractValidator<CreateRecipeDto>
{
    public CreateRecipeDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Description is required.");

        RuleFor(x => x.Difficulty)
            .IsInEnum()
            .WithMessage("Difficulty must be a valid value.");

        RuleFor(x => x.PreparationTime)
            .GreaterThan(0)
            .WithMessage("Preparation time must be greater than 0.");

        RuleFor(x => x.CategoryId)
            .NotEmpty()
            .WithMessage("Category ID is required.");
    }
}