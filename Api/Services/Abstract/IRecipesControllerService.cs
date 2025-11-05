using Api.Dtos.Recipes;
using LanguageExt;

namespace Api.Services.Abstract;

public interface IRecipesControllerService
{
    Task<Option<RecipeDto>> Get(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<RecipeDto>> GetAll(CancellationToken cancellationToken);
}