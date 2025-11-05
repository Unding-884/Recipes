using Domain.Entities;
using Domain.Ids;

namespace tests.Tests.Data;

public static class StepsData
{
    public static Step FirstTestStep(RecipeId recipeId) 
        => Step.New(
            StepId.New(), 
            recipeId, 
            1, 
            "First test step instruction");
    
    public static Step SecondTestStep(RecipeId recipeId) 
        => Step.New(
            StepId.New(), 
            recipeId, 
            2, 
            "Second test step instruction");
    
    public static Step ThirdTestStep(RecipeId recipeId) 
        => Step.New(
            StepId.New(), 
            recipeId, 
            3, 
            "Third test step instruction");
    
    public static Step PreheatOvenStep(RecipeId recipeId) 
        => Step.New(
            StepId.New(), 
            recipeId, 
            1, 
            "Preheat oven to 180°C (350°F)");
    
    public static Step MixIngredientsStep(RecipeId recipeId) 
        => Step.New(
            StepId.New(), 
            recipeId, 
            2, 
            "Mix all dry ingredients in a large bowl");
    
    public static Step BakeStep(RecipeId recipeId) 
        => Step.New(
            StepId.New(), 
            recipeId, 
            3, 
            "Bake for 30-35 minutes until golden brown");
}