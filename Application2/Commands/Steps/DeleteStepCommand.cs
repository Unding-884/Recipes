using Domain.Entities;
using LanguageExt;
using MediatR;

namespace Application.Commands.Steps;

public record DeleteStepCommand : IRequest<Either<StepException, Step>>
{
    public required Guid Id { get; init; }
}