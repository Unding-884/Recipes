using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class IngredientRepository(ApplicationDbContext context) : IIngredientRepository, IIngredientQueries
{
    public async Task<Ingredient> AddAsync(Ingredient ingredient, CancellationToken cancellationToken)
    {
        await context.Ingredients.AddAsync(ingredient, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return ingredient;
    }

    public async Task<Ingredient> UpdateAsync(Ingredient ingredient, CancellationToken cancellationToken)
    {
        context.Ingredients.Update(ingredient);
        await context.SaveChangesAsync(cancellationToken);

        return ingredient;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var ingredientId = new IngredientId(id);
        var ingredient = await context.Ingredients.FindAsync(new object[] { ingredientId }, cancellationToken);
        if (ingredient != null)
        {
            context.Ingredients.Remove(ingredient);
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<Option<Ingredient>> GetByNameAndRecipeIdAsync(string name, Guid recipeId, CancellationToken cancellationToken)
    {
        var entity = await context.Ingredients
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Name == name && x.RecipeId == new RecipeId(recipeId), cancellationToken);

        return entity ?? Option<Ingredient>.None;
    }

    public async Task<Option<Ingredient>> GetByIdAsync(IngredientId id, CancellationToken cancellationToken)
    {
        var entity = await context.Ingredients
            .Include(x => x.Recipe)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Ingredient>.None;
    }

    public async Task<Ingredient?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await context.Ingredients
            .Include(x => x.Recipe)
            .FirstOrDefaultAsync(x => x.Id == new IngredientId(id), cancellationToken);
    }

    public async Task<IReadOnlyList<Ingredient>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.Ingredients
            .Include(x => x.Recipe)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Ingredient>> GetByRecipeIdAsync(Guid recipeId, CancellationToken cancellationToken)
    {
        return await context.Ingredients
            .Include(x => x.Recipe)
            .AsNoTracking()
            .Where(x => x.RecipeId == new RecipeId(recipeId))
            .ToListAsync(cancellationToken);
    }
}