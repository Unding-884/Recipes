using Api.Dtos.Ingredients;
using LanguageExt;

namespace Api.Services.Abstract;

public interface IIngredientsControllerService
{
    Task<Option<IngredientDto>> Get(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<IngredientDto>> GetAll(CancellationToken cancellationToken);
    Task<IReadOnlyList<IngredientDto>> GetByRecipe(Guid recipeId, CancellationToken cancellationToken);
}