using Domain.Entities;
using Domain.Ids;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IRecipeCommentQueries
{
    Task<IReadOnlyList<RecipeComment>> GetAllAsync(CancellationToken cancellationToken);
    Task<Option<RecipeComment>> GetByIdAsync(RecipeCommentId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<RecipeComment>> GetByRecipeIdAsync(RecipeId recipeId, CancellationToken cancellationToken);
}
