using FluentValidation;

namespace Application.Commands.Recipes;

public class UpdateRecipeCommandValidator : AbstractValidator<UpdateRecipeCommand>
{
    public UpdateRecipeCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MinimumLength(3).MaximumLength(255);
        RuleFor(x => x.Description).NotEmpty().MinimumLength(3).MaximumLength(2000);
        RuleFor(x => x.Difficulty).IsInEnum();
        RuleFor(x => x.PreparationTime).GreaterThan(0);
        RuleFor(x => x.CategoryId).NotEmpty();
    }
}