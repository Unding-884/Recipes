using Domain.Ids;

namespace Application.Commands.Ingredients;

public abstract class IngredientException(IngredientId ingredientId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public IngredientId IngredientId { get; } = ingredientId;
}

public class IngredientAlreadyExistException(IngredientId ingredientId) 
    : IngredientException(ingredientId, $"Ingredient already exists under id {ingredientId}");

public class IngredientNotFoundException(IngredientId ingredientId) 
    : IngredientException(ingredientId, $"Ingredient not found under id {ingredientId}");

public class UnhandledIngredientException(IngredientId ingredientId, Exception? innerException = null)
    : IngredientException(ingredientId, "Unexpected error occurred", innerException);