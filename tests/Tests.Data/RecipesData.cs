using Domain.Entities;
using Domain.Ids;

namespace tests.Tests.Data;

public static class RecipesData
{
    public static Recipe FirstTestRecipe(CategoryId categoryId) 
        => Recipe.New(
            RecipeId.New(), 
            "First test recipe", 
            "Description for first test recipe", 
            DifficultyLevel.Easy, 
            30, 
            categoryId);
    
    public static Recipe SecondTestRecipe(CategoryId categoryId) 
        => Recipe.New(
            RecipeId.New(), 
            "Second test recipe", 
            "Description for second test recipe", 
            DifficultyLevel.Medium, 
            45, 
            categoryId);
    
    public static Recipe ChocolateCakeRecipe(CategoryId categoryId) 
        => Recipe.New(
            RecipeId.New(), 
            "Chocolate Cake", 
            "Delicious chocolate cake with rich frosting", 
            DifficultyLevel.Hard, 
            90, 
            categoryId);
    
    public static Recipe QuickSaladRecipe(CategoryId categoryId) 
        => Recipe.New(
            RecipeId.New(), 
            "Quick Garden Salad", 
            "Fresh and healthy garden salad", 
            DifficultyLevel.Easy, 
            15, 
            categoryId);
}