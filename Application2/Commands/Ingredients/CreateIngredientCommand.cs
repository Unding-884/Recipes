using Application.Commands.Ingredients;
using Domain.Entities;
using LanguageExt;
using MediatR;

namespace Application.Commands.Ingredients;

public record CreateIngredientCommand : IRequest<Either<IngredientException, Ingredient>>
{
    public required Guid RecipeId { get; init; }
    public required string Name { get; init; }
    public required string Quantity { get; init; }
}