using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.RecipeComments;

public record UpdateRecipeCommentDto(
    Guid Id,
    Guid RecipeId,
    string Title,
    string Content);