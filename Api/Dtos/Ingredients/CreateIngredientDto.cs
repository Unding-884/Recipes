namespace Api.Dtos.Ingredients;

public record CreateIngredientDto(
    Guid RecipeId,
    string Name,
    string Quantity);