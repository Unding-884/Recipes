using FluentValidation;

namespace Application.Commands.RecipeComments;

public class CreateRecipeCommentCommandValidator : AbstractValidator<CreateRecipeCommentCommand>
{
    public CreateRecipeCommentCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Content).NotEmpty().MaximumLength(5000);
        RuleFor(x => x.RecipeId).NotEmpty();
    }
}