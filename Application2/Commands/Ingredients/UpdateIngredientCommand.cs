using Application.Commands.Ingredients;
using Domain.Entities;
using LanguageExt;
using MediatR;

namespace Application.Commands;

public record UpdateIngredientCommand : IRequest<Either<IngredientException, Ingredient>>
{
    public required Guid Id { get; init; }
    public required Guid RecipeId { get; init; }
    public required string Name { get; init; }
    public required string Quantity { get; init; }
}