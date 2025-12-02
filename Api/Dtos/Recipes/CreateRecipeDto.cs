using Domain.Entities;

namespace Api.Dtos.Recipes;

public record CreateRecipeDto(
    string Title,
    string Description,
    DifficultyLevel Difficulty,
    int PreparationTime,
    IReadOnlyList<Guid> Categories);