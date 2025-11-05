using Application.Commands.Ingredients;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using MediatR;

namespace Application.Handlers;

public class CreateIngredientCommandHandler(IIngredientRepository ingredientRepository)
    : IRequestHandler<CreateIngredientCommand, Either<IngredientException, Ingredient>>
{
    public async Task<Either<IngredientException, Ingredient>> Handle(
        CreateIngredientCommand request,
        CancellationToken cancellationToken)
    {
        var existingIngredient = await ingredientRepository.GetByNameAndRecipeIdAsync(
            request.Name, 
            request.RecipeId, 
            cancellationToken);

        return await existingIngredient.MatchAsync(
            i => Task.FromResult<Either<IngredientException, Ingredient>>(new IngredientAlreadyExistException(i.Id)),
            () => CreateEntity(request, cancellationToken));
    }

    private async Task<Either<IngredientException, Ingredient>> CreateEntity(
        CreateIngredientCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var ingredient = await ingredientRepository.AddAsync(
                Ingredient.New(
                    IngredientId.New(),
                    new RecipeId(request.RecipeId),
                    request.Name,
                    request.Quantity),
                cancellationToken);

            return ingredient;
        }
        catch (Exception exception)
        {
            return new UnhandledIngredientException(IngredientId.Empty(), exception);
        }
    }
}