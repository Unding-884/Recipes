using Application.Commands.RecipeComments;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Queries;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Handlers;

public class UpdateRecipeCommentCommandHandler(
    IRecipeCommentRepository recipeCommentRepository,
    IRecipeCommentQueries recipeCommentQueries,
    IRecipeQueries recipeQueries) 
    : IRequestHandler<UpdateRecipeCommentCommand, Either<RecipeCommentException, RecipeComment>>
{
    public async Task<Either<RecipeCommentException, RecipeComment>> Handle(
        UpdateRecipeCommentCommand request,
        CancellationToken cancellationToken)
    {
        var recipeCommentId = new RecipeCommentId(request.Id);
        var recipeComment = await recipeCommentQueries.GetByIdAsync(recipeCommentId, cancellationToken);

        return await recipeComment.MatchAsync(
            rc => CheckRecipeExists(request.RecipeId, cancellationToken)
                .BindAsync(_ => UpdateEntity(rc, request, cancellationToken)),
            () => new RecipeCommentNotFoundException(recipeCommentId));
    }

    private async Task<Either<RecipeCommentException, Unit>> CheckRecipeExists(
        Guid recipeId,
        CancellationToken cancellationToken)
    {
        var recipe = await recipeQueries.GetByIdAsync(new RecipeId(recipeId), cancellationToken);

        return recipe.Match<Either<RecipeCommentException, Unit>>(
            _ => Unit.Default,
            () => new RecipeCommentRecipeNotFoundException(RecipeCommentId.Empty(), new RecipeId(recipeId)));
    }

    private async Task<Either<RecipeCommentException, RecipeComment>> UpdateEntity(
        RecipeComment recipeComment,
        UpdateRecipeCommentCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            recipeComment.Update(request.Title, request.Content);
            return await recipeCommentRepository.UpdateAsync(recipeComment, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UnhandledRecipeCommentException(recipeComment.Id, exception);
        }
    }
}