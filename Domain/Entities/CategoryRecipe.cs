using Domain.Ids;

namespace Domain.Entities;

public class CategoryRecipe
{
    public CategoryId CategoryId { get; private set; }
    public Category? Category { get; private set; }

    public RecipeId RecipeId { get; private set; }
    public Recipe? Recipe { get; private set; }

    // for EF Core
    private CategoryRecipe()
    {
        CategoryId = null!;
        RecipeId = null!;
    }

    private CategoryRecipe(CategoryId categoryId, RecipeId recipeId)
    {
        CategoryId = categoryId;
        RecipeId = recipeId;
    }

    public static CategoryRecipe New(CategoryId categoryId, RecipeId recipeId)
        => new(categoryId, recipeId);
}