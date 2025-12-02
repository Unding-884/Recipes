using Domain.Entities;
using Domain.Ids;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IRecipeCommentRepository
{
    Task<RecipeComment> AddAsync(RecipeComment entity, CancellationToken cancellationToken);
    Task<RecipeComment> UpdateAsync(RecipeComment entity, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    
}
