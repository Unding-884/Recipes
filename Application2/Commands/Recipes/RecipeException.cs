using Domain.Ids;

namespace Application.Commands.Recipes;

public abstract class RecipeException(RecipeId recipeId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public RecipeId RecipeId { get; } = recipeId;
}

public class RecipeAlreadyExistException(RecipeId recipeId) 
    : RecipeException(recipeId, $"Recipe already exists under id {recipeId}");

public class RecipeNotFoundException(RecipeId recipeId) 
    : RecipeException(recipeId, $"Recipe not found under id {recipeId}");

public class RecipeCategoriesNotFoundException(RecipeId recipeId, IReadOnlyList<Guid> missingCategoryIds)
    : RecipeException(recipeId, $"Categories not found: {string.Join(", ", missingCategoryIds)}");

public class UnhandledRecipeException(RecipeId recipeId, Exception? innerException = null)
    : RecipeException(recipeId, "Unexpected error occurred", innerException);