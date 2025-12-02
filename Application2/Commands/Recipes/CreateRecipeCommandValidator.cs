using FluentValidation;

namespace Application.Commands.Recipes;

public class CreateRecipeCommandValidator : AbstractValidator<CreateRecipeCommand>
{
    public CreateRecipeCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(255)
            .WithMessage("Title cannot exceed 255 characters.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Description is required.")
            .MaximumLength(2000)
            .WithMessage("Description cannot exceed 2000 characters.");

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