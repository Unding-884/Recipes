using Api.Dtos.Recipes;
using Api.Services.Abstract;
using Application.Common.Interfaces.Queries;
using Domain.Ids;
using LanguageExt;

namespace Api.Services.Implementation;

public class RecipesControllerService(IRecipeQueries recipeQueries) : IRecipesControllerService
{
    public async Task<Option<RecipeDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var recipe = await recipeQueries.GetByIdAsync(new RecipeId(id), cancellationToken);
        return recipe.Match(
            r => RecipeDto.FromDomainModel(r),
            () => Option<RecipeDto>.None);
    }

    public async Task<IReadOnlyList<RecipeDto>> GetAll(CancellationToken cancellationToken)
    {
        var recipes = await recipeQueries.GetAllAsync(cancellationToken);
        return recipes.Select(RecipeDto.FromDomainModel).ToList();
    }
}