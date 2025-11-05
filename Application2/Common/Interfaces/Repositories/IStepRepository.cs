using Domain.Entities;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IStepRepository
{
    Task<Step> AddAsync(Step entity, CancellationToken cancellationToken);
    Task<Step> UpdateAsync(Step entity, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    Task<Option<Step>> GetByStepNumberAndRecipeIdAsync(int stepNumber, Guid recipeId, CancellationToken cancellationToken);
}
