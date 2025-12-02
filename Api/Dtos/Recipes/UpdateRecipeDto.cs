using Domain.Entities;

namespace Api.Dtos.Recipes;

public record UpdateRecipeDto(
    Guid Id,
    string Title,
    string Description,
    DifficultyLevel Difficulty,
    int PreparationTime,
    IReadOnlyList<Guid> Categories);