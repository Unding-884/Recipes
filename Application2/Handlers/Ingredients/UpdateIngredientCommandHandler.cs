using Application.Commands;
using Application.Commands.Ingredients;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Queries;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Handlers;

public class UpdateIngredientCommandHandler(
    IIngredientRepository ingredientRepository,
    IIngredientQueries ingredientQueries) : IRequestHandler<UpdateIngredientCommand, Either<IngredientException, Ingredient>>
{
    public async Task<Either<IngredientException, Ingredient>> Handle(
        UpdateIngredientCommand request,
        CancellationToken cancellationToken)
    {
        var ingredientId = new IngredientId(request.Id);
        var ingredient = await ingredientQueries.GetByIdAsync(ingredientId, cancellationToken);

        return await ingredient.MatchAsync(
            i => CheckDuplicates(i.Id, request.Name, request.RecipeId, cancellationToken)
                .BindAsync(_ => UpdateEntity(i, request, cancellationToken)),
            () => new IngredientNotFoundException(ingredientId));
    }

    private async Task<Either<IngredientException, Ingredient>> UpdateEntity(
        Ingredient ingredient,
        UpdateIngredientCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            ingredient.Update(request.Name, request.Quantity);
            return await ingredientRepository.UpdateAsync(ingredient, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UnhandledIngredientException(ingredient.Id, exception);
        }
    }

    private async Task<Either<IngredientException, Unit>> CheckDuplicates(
        IngredientId currentIngredientId,
        string name,
        Guid recipeId,
        CancellationToken cancellationToken)
    {
        var ingredient = await ingredientRepository.GetByNameAndRecipeIdAsync(name, recipeId, cancellationToken);

        return ingredient.Match<Either<IngredientException, Unit>>(
            i => i.Id.Equals(currentIngredientId) ? Unit.Default : new IngredientAlreadyExistException(i.Id),
            () => Unit.Default);
    }
}