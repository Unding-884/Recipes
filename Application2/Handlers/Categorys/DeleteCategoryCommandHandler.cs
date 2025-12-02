using Application.Commands.Categorys;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Queries;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Handlers;

public class DeleteCategoryCommandHandler(
    ICategoryRepository categoryRepository,
    ICategoryRecipeQueries categoryRecipeQueries) : IRequestHandler<DeleteCategoryCommand>
{
    public async Task Handle(
        DeleteCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var categoryId = new CategoryId(request.Id.Value);
        var category = await categoryRepository.GetByIdAsync(categoryId, cancellationToken);

        if (category.IsNone)
        {
            throw new CategoryNotFoundException(categoryId);
        }

        var recipeCount = await categoryRecipeQueries.GetRecipeCountByCategoryIdAsync(categoryId, cancellationToken);
        
        if (recipeCount > 0)
        {
            throw new CategoryHasRelatedRecipesException(categoryId, recipeCount);
        }

        await categoryRepository.DeleteAsync(categoryId.Value, cancellationToken);
    }
}