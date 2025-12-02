using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.RecipeComments;

public record CreateRecipeCommentDto(
    Guid RecipeId,
    string Title,
    string Content);