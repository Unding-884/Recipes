using FluentValidation;

namespace Application.Commands.Ingredients;

public class UpdateIngredientCommandValidator : AbstractValidator<UpdateIngredientCommand>
{
    public UpdateIngredientCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.RecipeId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MinimumLength(2).MaximumLength(255);
        RuleFor(x => x.Quantity).NotEmpty().MinimumLength(1).MaximumLength(100);
    }
}