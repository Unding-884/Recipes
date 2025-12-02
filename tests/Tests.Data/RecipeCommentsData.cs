using Domain.Entities;
using Domain.Ids;

namespace tests.Tests.Data;

public static class RecipeCommentsData
{
    public static RecipeComment FirstTestComment(RecipeId recipeId)
    {
        return RecipeComment.New(
            RecipeCommentId.New(),
            recipeId,
            "Great Recipe!",
            "This recipe was amazing and easy to follow. I will definitely make it again!");
    }

    public static RecipeComment SecondTestComment(RecipeId recipeId)
    {
        return RecipeComment.New(
            RecipeCommentId.New(),
            recipeId,
            "Good but needs improvement",
            "The recipe is good overall, but I think adding more spices would make it better.");
    }

    public static RecipeComment ThirdTestComment(RecipeId recipeId)
    {
        return RecipeComment.New(
            RecipeCommentId.New(),
            recipeId,
            "Perfect!",
            "Absolutely perfect recipe. My family loved it!");
    }
}