using Domain.Entities;
using Domain.Ids;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IRecipeRepository
{
    Task<Recipe> AddAsync(Recipe entity, CancellationToken cancellationToken);
    Task<Recipe> UpdateAsync(Recipe entity, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    Task<Option<Recipe>> GetByTitleAsync(string title, CancellationToken cancellationToken);
    Task<Option<Recipe>> GetByIdAsync(RecipeId id, CancellationToken cancellationToken);
}
