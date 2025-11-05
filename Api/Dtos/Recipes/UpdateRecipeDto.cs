using Domain.Entities;
using Domain.Ids;

namespace Api.Dtos.Recipes;

public record UpdateRecipeDto(
    Guid Id,
    string Title,
    string Description,
    DifficultyLevel Difficulty,
    int PreparationTime,
    CategoryId CategoryId);