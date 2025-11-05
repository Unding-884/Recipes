using Api.Dtos.Ingredients;
using Api.Services.Abstract;
using Application.Common.Interfaces.Queries;
using LanguageExt;

namespace Api.Services.Implementation;

public class IngredientsControllerService(IIngredientQueries ingredientQueries) : IIngredientsControllerService
{
    public async Task<Option<IngredientDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var ingredient = await ingredientQueries.GetByIdAsync(id, cancellationToken);
        return ingredient != null 
            ? Option<IngredientDto>.Some(IngredientDto.FromDomainModel(ingredient)) 
            : Option<IngredientDto>.None;
    }

    public async Task<IReadOnlyList<IngredientDto>> GetAll(CancellationToken cancellationToken)
    {
        var ingredients = await ingredientQueries.GetAllAsync(cancellationToken);
        return ingredients.Select(IngredientDto.FromDomainModel).ToList();
    }

    public async Task<IReadOnlyList<IngredientDto>> GetByRecipe(Guid recipeId, CancellationToken cancellationToken)
    {
        var ingredients = await ingredientQueries.GetByRecipeIdAsync(recipeId, cancellationToken);
        return ingredients.Select(IngredientDto.FromDomainModel).ToList();
    }
}