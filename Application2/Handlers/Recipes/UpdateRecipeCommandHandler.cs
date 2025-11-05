using Application.Commands.Recipes;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Queries;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Handlers;

public class UpdateRecipeCommandHandler(
    IRecipeRepository recipeRepository,
    IRecipeQueries recipeQueries) : IRequestHandler<UpdateRecipeCommand, Either<RecipeException, Recipe>>
{
    public async Task<Either<RecipeException, Recipe>> Handle(
        UpdateRecipeCommand request,
        CancellationToken cancellationToken)
    {
        var recipeId = new RecipeId(request.Id);
        var recipe = await recipeQueries.GetByIdAsync(recipeId, cancellationToken);

        return await recipe.MatchAsync(
            r => CheckDuplicates(r.Id, request.Title, cancellationToken)
                .BindAsync(_ => UpdateEntity(r, request, cancellationToken)),
            () => new RecipeNotFoundException(recipeId));
    }

    private async Task<Either<RecipeException, Recipe>> UpdateEntity(
        Recipe recipe,
        UpdateRecipeCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            recipe.Update(
                request.Title,
                request.Description,
                request.Difficulty,
                request.PreparationTime,
                request.CategoryId);

            return await recipeRepository.UpdateAsync(recipe, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UnhandledRecipeException(recipe.Id, exception);
        }
    }

    private async Task<Either<RecipeException, Unit>> CheckDuplicates(
        RecipeId currentRecipeId,
        string title,
        CancellationToken cancellationToken)
    {
        Option<Recipe> recipe = await recipeRepository.GetByTitleAsync(title, cancellationToken);

        return recipe.Match<Either<RecipeException, Unit>>(
            r => r.Id.Equals(currentRecipeId) ? Unit.Default : new RecipeAlreadyExistException(r.Id),
            () => Unit.Default);
    }
}