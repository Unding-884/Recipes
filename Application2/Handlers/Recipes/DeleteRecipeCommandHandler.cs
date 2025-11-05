using Application.Commands.Recipes;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Queries;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using MediatR;

namespace Application.Handlers;

public class DeleteRecipeCommandHandler(
    IRecipeRepository recipeRepository,
    IRecipeQueries recipeQueries) : IRequestHandler<DeleteRecipeCommand, Either<RecipeException, Recipe>>
{
    public async Task<Either<RecipeException, Recipe>> Handle(
        DeleteRecipeCommand request,
        CancellationToken cancellationToken)
    {
        var recipeId = new RecipeId(request.Id);
        var recipe = await recipeQueries.GetByIdAsync(recipeId, cancellationToken);

        return await recipe.MatchAsync(
            r => DeleteEntity(r, cancellationToken),
            () => new RecipeNotFoundException(recipeId));
    }

    private async Task<Either<RecipeException, Recipe>> DeleteEntity(
        Recipe recipe,
        CancellationToken cancellationToken)
    {
        try
        {
            await recipeRepository.DeleteAsync(recipe.Id.Value, cancellationToken);
            return recipe;
        }
        catch (Exception exception)
        {
            return new UnhandledRecipeException(recipe.Id, exception);
        }
    }
}