using Domain.Entities;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface ICategoryRepository
{ 
    Task<Category> AddAsync(Category entity, CancellationToken cancellationToken);
    Task<Category> UpdateAsync(Category entity, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    Task<Option<Category>> GetByNameAsync(string name, CancellationToken cancellationToken);
    Task<Option<Category>> GetByIdAsync(Domain.Ids.CategoryId id, CancellationToken cancellationToken);
}
