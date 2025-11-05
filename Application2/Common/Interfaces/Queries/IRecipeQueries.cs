using Domain.Entities;
using Domain.Ids;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IRecipeQueries
{
    Task<IReadOnlyList<Recipe>> GetAllAsync(CancellationToken cancellationToken);
    //Task<Recipe?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Option<Recipe>> GetByIdAsync(RecipeId id, CancellationToken cancellationToken);
}
