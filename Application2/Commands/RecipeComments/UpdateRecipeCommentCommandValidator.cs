using FluentValidation;

namespace Application.Commands.RecipeComments;

public class UpdateRecipeCommentCommandValidator : AbstractValidator<UpdateRecipeCommentCommand>
{
    public UpdateRecipeCommentCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.RecipeId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MinimumLength(2).MaximumLength(255);
        RuleFor(x => x.Content).NotEmpty().MinimumLength(10).MaximumLength(5000);
    }
}