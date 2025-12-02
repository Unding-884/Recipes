using Domain.Ids;

namespace Application.Commands.RecipeComments;

public abstract class RecipeCommentException(RecipeCommentId recipeCommentId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public RecipeCommentId RecipeCommentId { get; } = recipeCommentId;
}

public class RecipeCommentAlreadyExistException(RecipeCommentId recipeCommentId) 
    : RecipeCommentException(recipeCommentId, $"Recipe comment already exists under id {recipeCommentId}");

public class RecipeCommentNotFoundException(RecipeCommentId recipeCommentId) 
    : RecipeCommentException(recipeCommentId, $"Recipe comment not found under id {recipeCommentId}");

public class RecipeCommentRecipeNotFoundException(RecipeCommentId recipeCommentId, RecipeId recipeId) 
    : RecipeCommentException(recipeCommentId, $"Recipe with id {recipeId} not found for comment {recipeCommentId}");

public class UnhandledRecipeCommentException(RecipeCommentId recipeCommentId, Exception? innerException = null)
    : RecipeCommentException(recipeCommentId, "Unexpected error occurred", innerException);