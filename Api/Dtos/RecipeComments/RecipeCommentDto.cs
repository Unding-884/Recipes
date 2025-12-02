using Domain.Entities;

namespace Api.Dtos.RecipeComments;

public record RecipeCommentDto(
    Guid? Id,
    Guid RecipeId,
    string Title,
    string Content,
    DateTime CreatedAt,
    DateTime? UpdatedAt)
{
    public static RecipeCommentDto FromDomainModel(RecipeComment recipeComment)
    {
        return new RecipeCommentDto(
            recipeComment.Id.Value,
            recipeComment.RecipeId.Value,
            recipeComment.Title,
            recipeComment.Content,
            recipeComment.CreatedAt,
            recipeComment.UpdatedAt);
    }
}