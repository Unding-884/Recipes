using FluentValidation;

namespace Application.Commands.Ingredients;

public class DeleteIngredientCommandValidator : AbstractValidator<DeleteIngredientCommand>
{
    public DeleteIngredientCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}