using Application.Commands.Recipes;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Queries;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Handlers;

public class UpdateRecipeCommandHandler(
    IApplicationDbContext applicationDbContext,
    IRecipeRepository recipeRepository,
    IRecipeQueries recipeQueries,
    ICategoryRepository categoryRepository,
    ICategoryRecipeRepository categoryRecipeRepository) 
    : IRequestHandler<UpdateRecipeCommand, Either<RecipeException, Recipe>>
{
    public async Task<Either<RecipeException, Recipe>> Handle(
        UpdateRecipeCommand request,
        CancellationToken cancellationToken)
    {
        using var transaction = await applicationDbContext.BeginTransactionAsync(cancellationToken);
        try
        {
            var result = await HandleAsync(request, cancellationToken);
            if (result.IsLeft)
            {
                transaction.Rollback();
            }
            else
            {
                transaction.Commit();
            }

            return result;
        }
        catch (Exception exception)
        {
            transaction.Rollback();
            return new UnhandledRecipeException(RecipeId.Empty(), exception);
        }
    }

    private async Task<Either<RecipeException, Recipe>> HandleAsync(
        UpdateRecipeCommand request,
        CancellationToken cancellationToken)
    {
        var categoriesIds = request.Categories.Select(x => new CategoryId(x)).ToList();
        var recipeId = new RecipeId(request.Id);

        var recipe = await recipeQueries.GetByIdAsync(recipeId, cancellationToken);
        return await recipe.MatchAsync(
            r => CheckDuplicates(r.Id, request.Title, cancellationToken)
                .BindAsync(_ => CheckCategories(request.Categories, cancellationToken)
                    .BindAsync(_ => UpdateEntity(request, r, cancellationToken)
                        .BindAsync(updatedRecipe => UpdateCategoriesAssignments(updatedRecipe, categoriesIds, cancellationToken)))),
            () => new RecipeNotFoundException(recipeId));
    }

    private async Task<Either<RecipeException, Recipe>> UpdateCategoriesAssignments(
        Recipe recipe,
        IReadOnlyList<CategoryId> inputCategoryIds,
        CancellationToken cancellationToken)
    {
        try
        {
            var sourceCategories = await categoryRecipeRepository.GetByRecipeIdAsync(recipe.Id, cancellationToken);

            var newCategoriesIds = inputCategoryIds
                .Where(ic => sourceCategories.All(sc => sc.CategoryId != ic))
                .ToList();
            
            var newCategoryRecipes = newCategoriesIds
                .Select(c => CategoryRecipe.New(c, recipe.Id))
                .ToList();
            
            if (newCategoryRecipes.Any())
            {
                await categoryRecipeRepository.AddRangeAsync(newCategoryRecipes, cancellationToken);
            }

            var unassignedCategories = sourceCategories
                .Where(sc => inputCategoryIds.All(ic => ic != sc.CategoryId))
                .ToList();
            
            if (unassignedCategories.Any())
            {
                await categoryRecipeRepository.RemoveRangeAsync(unassignedCategories, cancellationToken);
            }

            return recipe;
        }
        catch (Exception exception)
        {
            return new UnhandledRecipeException(recipe.Id, exception);
        }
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

    private async Task<Either<RecipeException, Recipe>> UpdateEntity(
        UpdateRecipeCommand request,
        Recipe recipe,
        CancellationToken cancellationToken)
    {
        try
        {
            recipe.UpdateDetails(
                request.Title,
                request.Description,
                request.Difficulty,
                request.PreparationTime);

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