using FluentValidation;

namespace Application.Commands.RecipeComments;

public class DeleteRecipeCommentCommandValidator : AbstractValidator<DeleteRecipeCommentCommand>
{
    public DeleteRecipeCommentCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}