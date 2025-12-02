using Domain.Entities;
using Domain.Ids;

namespace Application.Common.Interfaces.Repositories;

public interface ICategoryRecipeRepository
{
    Task<IReadOnlyList<CategoryRecipe>> AddRangeAsync(
        IReadOnlyList<CategoryRecipe> entities,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<CategoryRecipe>> RemoveRangeAsync(
        IReadOnlyList<CategoryRecipe> entities,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<CategoryRecipe>> GetByRecipeIdAsync(
        RecipeId recipeId,
        CancellationToken cancellationToken);
}