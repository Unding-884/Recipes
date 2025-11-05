using Domain.Ids;

namespace Application.Commands.Categorys;

public abstract class CategoryException(CategoryId categoryId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public CategoryId categoryId { get; } = categoryId;
}

public class CategoryAlreadyExistException(CategoryId categoryId) : CategoryException(categoryId, $"Category already exists under id {categoryId}");

public class CategoryNotFoundException(CategoryId categoryId) : CategoryException(categoryId, $"Category not found under id {categoryId}");

public class CategoryHasRelatedRecipesException(CategoryId categoryId, int recipeCount) 
    : CategoryException(categoryId, $"Cannot delete category {categoryId} because it has {recipeCount} related recipe(s)");

public class UnhandledCategoryException(CategoryId categoryId, Exception? innerException = null)
    : CategoryException(categoryId, "Unexpected error occurred", innerException);