using Domain.Entities;
using LanguageExt;
using MediatR;

namespace Application.Commands.Recipes;

public class UpdateRecipeCommand : IRequest<Either<RecipeException, Recipe>>
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DifficultyLevel Difficulty { get; set; }
    public int PreparationTime { get; set; }
    public IReadOnlyList<Guid> Categories { get; set; } = new List<Guid>();
}