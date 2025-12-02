using Domain.Entities;
using LanguageExt;
using MediatR;

namespace Application.Commands.RecipeComments;

public record CreateRecipeCommentCommand : IRequest<Either<RecipeCommentException, RecipeComment>>
{
    public required Guid RecipeId { get; init; }
    public required string Title { get; init; }
    public required string Content { get; init; }
}