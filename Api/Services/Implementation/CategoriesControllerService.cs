using Api.Dtos.Categories;
using Api.Services.Abstract;
using Application.Common.Interfaces.Queries;
using Domain.Ids;
using LanguageExt;

namespace Api.Services.Implementation;

public class CategoriesControllerService(ICategoryQueries categoryQueries) : ICategoriesControllerService
{
    public async Task<Option<CategoryDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var category = await categoryQueries.GetByIdAsync(new CategoryId(id), cancellationToken);
        return category.Match(
            r => CategoryDto.FromDomainModel(r),
            () => Option<CategoryDto>.None);
    }

    public async Task<IReadOnlyList<CategoryDto>> GetAll(CancellationToken cancellationToken)
    {
        var categories = await categoryQueries.GetAllAsync(cancellationToken);
        return categories.Select(CategoryDto.FromDomainModel).ToList();
    }
}