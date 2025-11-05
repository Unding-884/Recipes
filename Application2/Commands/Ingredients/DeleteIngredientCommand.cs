using MediatR;

namespace Application.Commands;

public record DeleteIngredientCommand : IRequest
{
    public required Guid Id { get; init; }
}