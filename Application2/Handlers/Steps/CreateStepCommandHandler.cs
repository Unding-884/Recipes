using Application.Commands.Steps;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using MediatR;

namespace Application.Handlers;

public class CreateStepCommandHandler(IStepRepository stepRepository)
    : IRequestHandler<CreateStepCommand, Either<StepException, Step>>
{
    public async Task<Either<StepException, Step>> Handle(
        CreateStepCommand request,
        CancellationToken cancellationToken)
    {
        var existingStep = await stepRepository.GetByStepNumberAndRecipeIdAsync(
            request.StepNumber,
            request.RecipeId,
            cancellationToken);

        return await existingStep.MatchAsync(
            s => Task.FromResult<Either<StepException, Step>>(new StepAlreadyExistException(s.Id)),
            () => CreateEntity(request, cancellationToken));
    }

    private async Task<Either<StepException, Step>> CreateEntity(
        CreateStepCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var step = await stepRepository.AddAsync(
                Step.New(
                    StepId.New(),
                    new RecipeId(request.RecipeId),
                    request.StepNumber,
                    request.Instruction),
                cancellationToken);

            return step;
        }
        catch (Exception exception)
        {
            return new UnhandledStepException(StepId.Empty(), exception);
        }
    }
}