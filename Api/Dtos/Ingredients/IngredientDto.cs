using Domain.Entities;
using Domain.Ids;

namespace Api.Dtos.Ingredients;

public record IngredientDto(
    IngredientId Id,
    RecipeId RecipeId,
    string Name,
    string Quantity,
    DateTime CreatedAt,
    DateTime? UpdatedAt)
{
    public static IngredientDto FromDomainModel(Ingredient ingredient)
    {
        return new IngredientDto(
            ingredient.Id,
            ingredient.RecipeId,
            ingredient.Name,
            ingredient.Quantity,
            ingredient.CreatedAt,
            ingredient.UpdatedAt);
    }
}