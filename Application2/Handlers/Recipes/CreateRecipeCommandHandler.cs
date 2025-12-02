using Application.Commands;
using Application.Commands.Recipes;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Handlers;

public class CreateRecipeCommandHandler(
    IRecipeRepository recipeRepository,
    ICategoryRepository categoryRepository)
    : IRequestHandler<CreateRecipeCommand, Either<RecipeException, Recipe>>
{
    public async Task<Either<RecipeException, Recipe>> Handle(
        CreateRecipeCommand request,
        CancellationToken cancellationToken)
    {
        var existingRecipe = await recipeRepository.GetByTitleAsync(request.Title, cancellationToken);

        return await existingRecipe.MatchAsync(
            r => Task.FromResult<Either<RecipeException, Recipe>>(new RecipeAlreadyExistException(r.Id)),
            () => CheckCategories(request.Categories, cancellationToken)
                .BindAsync(_ => CreateEntity(request, cancellationToken)));
    }

    private async Task<Either<RecipeException, Unit>> CheckCategories(
        IReadOnlyList<Guid> categories,
        CancellationToken cancellationToken)
    {
        var entities = await categoryRepository.GetByIdsAsync(
            categories.Select(x => new CategoryId(x)).ToList(),
            cancellationToken);

        var missingCategories = categories
            .Where(x => entities.All(y => y.Id.Value != x))
            .ToList();

        return missingCategories.Any()
            ? new RecipeCategoriesNotFoundException(RecipeId.Empty(), missingCategories)
            : Unit.Default;
    }

    private async Task<Either<RecipeException, Recipe>> CreateEntity(
        CreateRecipeCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var recipeId = RecipeId.New();

            var categories = request.Categories
                .Select(x => CategoryRecipe.New(new CategoryId(x), recipeId))
                .ToArray();

            var recipe = await recipeRepository.AddAsync(
                Recipe.New(
                    recipeId,
                    request.Title,
                    request.Description,
                    request.Difficulty,
                    request.PreparationTime,
                    categories),
                cancellationToken);

            return recipe;
        }
        catch (Exception exception)
        {
            return new UnhandledRecipeException(RecipeId.Empty(), exception);
        }
    }
}