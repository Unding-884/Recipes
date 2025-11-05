using Domain.Entities;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IIngredientRepository
{
    Task<Ingredient> AddAsync(Ingredient entity, CancellationToken cancellationToken);
    Task<Ingredient> UpdateAsync(Ingredient entity, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    Task<Option<Ingredient>> GetByNameAndRecipeIdAsync(string name, Guid recipeId, CancellationToken cancellationToken);
}