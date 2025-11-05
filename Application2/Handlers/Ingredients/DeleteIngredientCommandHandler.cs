using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Queries;
using MediatR;
using Application.Commands;

namespace Application.Handlers;

public class DeleteIngredientCommandHandler(
    IIngredientRepository ingredientRepository,
    IIngredientQueries ingredientQueries) : IRequestHandler<DeleteIngredientCommand>
{
    public async Task Handle(DeleteIngredientCommand request, CancellationToken cancellationToken)
    {
        var ingredient = await ingredientQueries.GetByIdAsync(request.Id, cancellationToken);
        
        if (ingredient == null)
        {
            throw new ArgumentException($"Ingredient with ID {request.Id} not found.");
        }

        await ingredientRepository.DeleteAsync(request.Id, cancellationToken);
    }
}