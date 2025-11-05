using Domain.Entities;
using Domain.Ids;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IIngredientQueries
{
    Task<IReadOnlyList<Ingredient>> GetAllAsync(CancellationToken cancellationToken);
    Task<Ingredient?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Option<Ingredient>> GetByIdAsync(IngredientId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Ingredient>> GetByRecipeIdAsync(Guid recipeId, CancellationToken cancellationToken);
}
