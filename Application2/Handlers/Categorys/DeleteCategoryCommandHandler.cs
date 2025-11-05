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
    IRecipeQueries recipeQueries) : IRequestHandler<DeleteCategoryCommand>
{
    public async Task Handle(
        DeleteCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var categoryId = new CategoryId(request.Id.Value);
        var category = await categoryRepository.GetByIdAsync(categoryId, cancellationToken);

        if(category.IsNone)
        {
            throw new CategoryNotFoundException(categoryId);
        }
        await categoryRepository.DeleteAsync(categoryId.Value, cancellationToken);
    }

    private async Task<Either<CategoryException, Unit>> CheckRelatedRecipes(
        Category category,
        CancellationToken cancellationToken)
    {
        try
        {
            var recipes = await recipeQueries.GetAllAsync(cancellationToken);
            var relatedRecipes = recipes.Where(r => r.CategoryId.Equals(category.Id)).ToList();

            if (relatedRecipes.Any())
            {
                return new CategoryHasRelatedRecipesException(
                    category.Id, 
                    relatedRecipes.Count);
            }

            return Unit.Default;
        }
        catch (Exception exception)
        {
            return new UnhandledCategoryException(category.Id, exception);
        }
    }

    private async Task<Either<CategoryException, Category>> DeleteEntity(
        Category category,
        CancellationToken cancellationToken)
    {
        try
        {
            await categoryRepository.DeleteAsync(category.Id.Value, cancellationToken);
            return category;
        }
        catch (Exception exception)
        {
            return new UnhandledCategoryException(category.Id, exception);
        }
    }
}