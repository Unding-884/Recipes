using Domain.Entities;
using LanguageExt;
using MediatR;

namespace Application.Commands.Recipes;

public record CreateRecipeCommand : IRequest<Either<RecipeException, Recipe>>
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required DifficultyLevel Difficulty { get; init; }
    public required int PreparationTime { get; init; }
    public required IReadOnlyList<Guid> Categories { get; init; }
}