using FluentValidation;

namespace Application.Commands.Recipes;

public class CreateRecipeCommandValidator : AbstractValidator<CreateRecipeCommand>
{
    public CreateRecipeCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.PreparationTime).GreaterThan(0);
        RuleFor(x => x.CategoryId).NotEmpty();
    }
}