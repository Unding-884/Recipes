using FluentValidation;

namespace Application.Commands.Recipes;

public class UpdateRecipeCommandValidator : AbstractValidator<UpdateRecipeCommand>
{
    public UpdateRecipeCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Recipe ID is required.");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MinimumLength(3)
            .WithMessage("Title must be at least 3 characters.")
            .MaximumLength(255)
            .WithMessage("Title cannot exceed 255 characters.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Description is required.")
            .MinimumLength(3)
            .WithMessage("Description must be at least 3 characters.")
            .MaximumLength(2000)
            .WithMessage("Description cannot exceed 2000 characters.");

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