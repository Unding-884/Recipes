using Domain.Entities;
using Domain.Ids;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IStepQueries
{
    Task<IReadOnlyList<Step>> GetAllAsync(CancellationToken cancellationToken);
    Task<Step?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Option<Step>> GetByIdAsync(StepId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Step>> GetByRecipeIdAsync(Guid recipeId, CancellationToken cancellationToken);
}
