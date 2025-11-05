using Domain.Entities;
using LanguageExt;
using MediatR;

namespace Application.Commands.Steps;

public record UpdateStepCommand : IRequest<Either<StepException, Step>>
{
    public required Guid Id { get; init; }
    public required Guid RecipeId { get; init; }
    public required int StepNumber { get; init; }
    public required string Instruction { get; init; }
}