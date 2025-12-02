using Domain.Entities;
using Domain.Ids;

namespace Application.Common.Interfaces.Queries;

public interface ICategoryRecipeQueries
{
    Task<IReadOnlyList<CategoryRecipe>> GetByCategoryIdAsync(CategoryId categoryId, CancellationToken cancellationToken);
    Task<int> GetRecipeCountByCategoryIdAsync(CategoryId categoryId, CancellationToken cancellationToken);
}