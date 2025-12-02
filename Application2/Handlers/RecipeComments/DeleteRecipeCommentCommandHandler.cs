using Application.Commands.RecipeComments;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Queries;
using Domain.Ids;
using MediatR;

namespace Application.Handlers;

public class DeleteRecipeCommentCommandHandler(
    IRecipeCommentRepository recipeCommentRepository,
    IRecipeCommentQueries recipeCommentQueries) 
    : IRequestHandler<DeleteRecipeCommentCommand>
{
    public async Task Handle(
        DeleteRecipeCommentCommand request,
        CancellationToken cancellationToken)
    {
        var recipeCommentId = new RecipeCommentId(request.Id);
        var recipeComment = await recipeCommentQueries.GetByIdAsync(recipeCommentId, cancellationToken);

        if (recipeComment.IsNone)
        {
            throw new RecipeCommentNotFoundException(recipeCommentId);
        }

        await recipeCommentRepository.DeleteAsync(request.Id, cancellationToken);
    }
}