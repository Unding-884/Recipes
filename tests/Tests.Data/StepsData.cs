using Domain.Entities;
using Domain.Ids;

namespace tests.Tests.Data;

public static class StepsData
{
    public static Step FirstTestStep(RecipeId recipeId)
    {
        return Step.New(
            StepId.New(),
            recipeId,
            1,
            "First step: Prepare all ingredients");
    }

    public static Step SecondTestStep(RecipeId recipeId)
    {
        return Step.New(
            StepId.New(),
            recipeId,
            2,
            "Second step: Mix ingredients together");
    }

    public static Step ThirdTestStep(RecipeId recipeId)
    {
        return Step.New(
            StepId.New(),
            recipeId,
            3,
            "Third step: Cook according to instructions");
    }
}