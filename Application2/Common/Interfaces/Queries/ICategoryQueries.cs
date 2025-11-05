using Domain.Entities;
using Domain.Ids;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface ICategoryQueries
{
    Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken);
    //Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Option<Category>> GetByIdAsync(CategoryId id, CancellationToken cancellationToken);
}
