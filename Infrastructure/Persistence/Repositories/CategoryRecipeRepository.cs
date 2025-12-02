using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Ids;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class CategoryRecipeRepository(ApplicationDbContext context) 
    : ICategoryRecipeRepository, ICategoryRecipeQueries
{
    public async Task<IReadOnlyList<CategoryRecipe>> AddRangeAsync(
        IReadOnlyList<CategoryRecipe> entities,
        CancellationToken cancellationToken)
    {
        await context.CategoryRecipes.AddRangeAsync(entities, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return entities;
    }

    public async Task<IReadOnlyList<CategoryRecipe>> RemoveRangeAsync(
        IReadOnlyList<CategoryRecipe> entities,
        CancellationToken cancellationToken)
    {
        context.CategoryRecipes.RemoveRange(entities);
        await context.SaveChangesAsync(cancellationToken);

        return entities;
    }

    public async Task<IReadOnlyList<CategoryRecipe>> GetByRecipeIdAsync(
        RecipeId recipeId,
        CancellationToken cancellationToken)
    {
        return await context.CategoryRecipes
            .AsNoTracking()
            .Where(x => x.RecipeId.Equals(recipeId))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CategoryRecipe>> GetByCategoryIdAsync(
        CategoryId categoryId,
        CancellationToken cancellationToken)
    {
        return await context.CategoryRecipes
            .AsNoTracking()
            .Where(x => x.CategoryId.Equals(categoryId))
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetRecipeCountByCategoryIdAsync(
        CategoryId categoryId,
        CancellationToken cancellationToken)
    {
        return await context.CategoryRecipes
            .AsNoTracking()
            .Where(x => x.CategoryId.Equals(categoryId))
            .CountAsync(cancellationToken);
    }
}