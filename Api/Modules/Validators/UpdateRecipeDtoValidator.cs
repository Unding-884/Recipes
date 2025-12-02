using Api.Dtos.Recipes;
using FluentValidation;

namespace Api.Modules.Validators;

public class UpdateRecipeDtoValidator : AbstractValidator<UpdateRecipeDto>
{
    public UpdateRecipeDtoValidator()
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

        RuleFor(x => x.Categories)
            .NotEmpty()
            .WithMessage("At least one category is required.")
            .Must(categories => categories.All(c => c != Guid.Empty))
            .WithMessage("All category IDs must be valid.");
    }
}