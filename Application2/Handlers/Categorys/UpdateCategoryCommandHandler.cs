using Application.Commands.Categorys;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Handlers;

public class UpdateCategoryCommandHandler(
    ICategoryRepository categoryRepository) : IRequestHandler<UpdateCategoryCommand, Either<CategoryException, Category>>
{
    public async Task<Either<CategoryException, Category>> Handle(
        UpdateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var categoryId = new CategoryId(request.Id);
        var category = await categoryRepository.GetByIdAsync(categoryId, cancellationToken);

        return await category.MatchAsync(
            c => CheckDuplicates(c.Id, request.Name, cancellationToken)
                .BindAsync(_ => UpdateEntity(request, c, cancellationToken)),
            () => new CategoryNotFoundException(categoryId));
    }

    private async Task<Either<CategoryException, Category>> UpdateEntity(
        UpdateCategoryCommand request,
        Category category,
        CancellationToken cancellationToken)
    {
        try
        {
            category.Update(request.Name, request.Description);
            return await categoryRepository.UpdateAsync(category, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UnhandledCategoryException(category.Id, exception);
        }
    }

    private async Task<Either<CategoryException, Unit>> CheckDuplicates(
        CategoryId currentCategoryId,
        string name,
        CancellationToken cancellationToken)
    {
        var category = await categoryRepository.GetByNameAsync(name, cancellationToken);

        return category.Match<Either<CategoryException, Unit>>(
            c => c.Id.Equals(currentCategoryId) ? Unit.Default : new CategoryAlreadyExistException(c.Id),
            () => Unit.Default);
    }
}