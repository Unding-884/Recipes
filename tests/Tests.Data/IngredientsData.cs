using Domain.Entities;
using Domain.Ids;

namespace tests.Tests.Data;

public static class IngredientsData
{
    public static Ingredient FirstTestIngredient(RecipeId recipeId) 
        => Ingredient.New(
            IngredientId.New(), 
            recipeId, 
            "First test ingredient", 
            "100g");
    
    public static Ingredient SecondTestIngredient(RecipeId recipeId) 
        => Ingredient.New(
            IngredientId.New(), 
            recipeId, 
            "Second test ingredient", 
            "200ml");
    
    public static Ingredient FlourIngredient(RecipeId recipeId) 
        => Ingredient.New(
            IngredientId.New(), 
            recipeId, 
            "All-purpose flour", 
            "2 cups");
    
    public static Ingredient SugarIngredient(RecipeId recipeId) 
        => Ingredient.New(
            IngredientId.New(), 
            recipeId, 
            "Sugar", 
            "1 cup");
    
    public static Ingredient EggsIngredient(RecipeId recipeId) 
        => Ingredient.New(
            IngredientId.New(), 
            recipeId, 
            "Eggs", 
            "3 large");
}