using Domain.Entities;
using Domain.Ids;

namespace tests.Tests.Data;

public static class RecipesData
{
    public static Recipe FirstTestRecipe(CategoryId categoryId)
    {
        var recipeId = RecipeId.New();
        var categoryRecipe = CategoryRecipe.New(categoryId, recipeId);
        
        return Recipe.New(
            recipeId,
            "Classic Spaghetti Carbonara",
            "Traditional Italian pasta dish with eggs, cheese, and pancetta",
            DifficultyLevel.Medium,
            30,
            new[] { categoryRecipe });
    }

    public static Recipe SecondTestRecipe(CategoryId categoryId)
    {
        var recipeId = RecipeId.New();
        var categoryRecipe = CategoryRecipe.New(categoryId, recipeId);
        
        return Recipe.New(
            recipeId,
            "Chicken Stir Fry",
            "Quick and healthy Asian-inspired chicken and vegetable stir fry",
            DifficultyLevel.Easy,
            20,
            new[] { categoryRecipe });
    }

    public static Recipe ThirdTestRecipe(CategoryId categoryId)
    {
        var recipeId = RecipeId.New();
        var categoryRecipe = CategoryRecipe.New(categoryId, recipeId);
        
        return Recipe.New(
            recipeId,
            "Chocolate Lava Cake",
            "Decadent chocolate dessert with a molten center",
            DifficultyLevel.Hard,
            45,
            new[] { categoryRecipe });
    }

    public static Recipe CreateTestRecipeWithMultipleCategories(IReadOnlyList<CategoryId> categoryIds)
    {
        var recipeId = RecipeId.New();
        var categoryRecipes = categoryIds
            .Select(catId => CategoryRecipe.New(catId, recipeId))
            .ToArray();
        
        return Recipe.New(
            recipeId,
            "Multi-Category Recipe",
            "Recipe with multiple categories",
            DifficultyLevel.Medium,
            45,
            categoryRecipes);
    }
}