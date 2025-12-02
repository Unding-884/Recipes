using MediatR;

namespace Application.Commands.RecipeComments;

public record DeleteRecipeCommentCommand : IRequest
{
    public required Guid Id { get; init; }
}