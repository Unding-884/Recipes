using Api.Dtos.RecipeComments;
using FluentValidation;

namespace Api.Modules.Validators;

public class UpdateRecipeCommentDtoValidator : AbstractValidator<UpdateRecipeCommentDto>
{
    public UpdateRecipeCommentDtoValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Comment ID is required.");

        RuleFor(x => x.RecipeId)
            .NotEmpty()
            .WithMessage("Recipe ID is required.");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MinimumLength(2)
            .WithMessage("Title must be at least 2 characters long.")
            .MaximumLength(255)
            .WithMessage("Title cannot exceed 255 characters.");

        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Content is required.")
            .MinimumLength(10)
            .WithMessage("Content must be at least 10 characters long.")
            .MaximumLength(5000)
            .WithMessage("Content cannot exceed 5000 characters.");
    }
}