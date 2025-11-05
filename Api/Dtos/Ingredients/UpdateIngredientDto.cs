namespace Api.Dtos.Ingredients;

public record UpdateIngredientDto(
    Guid Id,
    Guid RecipeId,
    string Name,
    string Quantity);