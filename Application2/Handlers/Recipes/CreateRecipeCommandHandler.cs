using Application.Commands;
using Application.Commands.Recipes;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using MediatR;

namespace Application.Handlers;

public class CreateRecipeCommandHandler(IRecipeRepository recipeRepository)
    : IRequestHandler<CreateRecipeCommand, Either<RecipeException, Recipe>>
{
    public async Task<Either<RecipeException, Recipe>> Handle(
        CreateRecipeCommand request,
        CancellationToken cancellationToken)
    {
        var existingRecipe = await recipeRepository.GetByTitleAsync(request.Title, cancellationToken);

        return await existingRecipe.MatchAsync(
            r => Task.FromResult<Either<RecipeException, Recipe>>(new RecipeAlreadyExistException(r.Id)),
            () => CreateEntity(request, cancellationToken));
    }

    private async Task<Either<RecipeException, Recipe>> CreateEntity(
        CreateRecipeCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var recipe = await recipeRepository.AddAsync(
                Recipe.New(
                    RecipeId.New(),
                    request.Title,
                    request.Description,
                    request.Difficulty,
                    request.PreparationTime,
                    new CategoryId(request.CategoryId)),
                cancellationToken);

            return recipe;
        }
        catch (Exception exception)
        {
            return new UnhandledRecipeException(RecipeId.Empty(), exception);
        }
    }
}