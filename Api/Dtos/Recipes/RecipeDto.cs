using Domain.Entities;
using Domain.Ids;

namespace Api.Dtos.Recipes;

public record RecipeDto(
    RecipeId Id,
    string Title,
    string Description,
    DifficultyLevel Difficulty,
    int PreparationTime,
    IReadOnlyList<CategoryId> Categories,
    DateTime CreatedAt,
    DateTime? UpdatedAt)
{
    public static RecipeDto FromDomainModel(Recipe recipe)
    {
        return new RecipeDto(
            recipe.Id,
            recipe.Title,
            recipe.Description,
            recipe.Difficulty,
            recipe.PreparationTime,
            recipe.Categories.Select(c => c.CategoryId).ToList(),
            recipe.CreatedAt,
            recipe.UpdatedAt);
    }
}