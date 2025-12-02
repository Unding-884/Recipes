using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class RecipeRepository(ApplicationDbContext context) : IRecipeRepository, IRecipeQueries
{
    public async Task<Recipe> AddAsync(Recipe recipe, CancellationToken cancellationToken)
    {
        await context.Recipes.AddAsync(recipe, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return recipe;
    }

    public async Task<Recipe> UpdateAsync(Recipe recipe, CancellationToken cancellationToken)
    {
        context.Recipes.Update(recipe);
        await context.SaveChangesAsync(cancellationToken);

        return recipe;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var recipeId = new RecipeId(id);
        var recipe = await context.Recipes.FindAsync(new object[] { recipeId }, cancellationToken);
        if (recipe != null)
        {
            context.Recipes.Remove(recipe);
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<Option<Recipe>> GetByTitleAsync(string title, CancellationToken cancellationToken)
    {
        var entity = await context.Recipes
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Title == title, cancellationToken);

        return entity ?? Option<Recipe>.None;
    }

    public async Task<Option<Recipe>> GetByIdAsync(RecipeId id, CancellationToken cancellationToken)
    {
        var entity = await context.Recipes
            .Include(x => x.Categories)
                .ThenInclude(cr => cr.Category)
            .Include(x => x.Ingredients)
            .Include(x => x.Steps)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Recipe>.None;
    }

    public async Task<Recipe?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var recipeId = new RecipeId(id);
        return await context.Recipes
            .Include(x => x.Categories)
                .ThenInclude(cr => cr.Category)
            .Include(x => x.Ingredients)
            .Include(x => x.Steps)
            .FirstOrDefaultAsync(x => x.Id == recipeId, cancellationToken);
    }

    public async Task<IReadOnlyList<Recipe>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.Recipes
            .Include(x => x.Categories)
                .ThenInclude(cr => cr.Category)
            .Include(x => x.Ingredients)
            .Include(x => x.Steps)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}