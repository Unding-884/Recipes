using Api.Dtos.Categories;
using LanguageExt;

namespace Api.Services.Abstract;

public interface ICategoriesControllerService
{
    Task<Option<CategoryDto>> Get(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<CategoryDto>> GetAll(CancellationToken cancellationToken);
}