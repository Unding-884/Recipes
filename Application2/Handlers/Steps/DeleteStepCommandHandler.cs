using Application.Commands.Steps;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Queries;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using MediatR;

namespace Application.Handlers;

public class DeleteStepCommandHandler(
    IStepRepository stepRepository,
    IStepQueries stepQueries) : IRequestHandler<DeleteStepCommand, Either<StepException, Step>>
{
    public async Task<Either<StepException, Step>> Handle(
        DeleteStepCommand request,
        CancellationToken cancellationToken)
    {
        var stepId = new StepId(request.Id);
        var step = await stepQueries.GetByIdAsync(stepId, cancellationToken);

        return await step.MatchAsync(
            s => DeleteEntity(s, cancellationToken),
            () => new StepNotFoundException(stepId));
    }

    private async Task<Either<StepException, Step>> DeleteEntity(
        Step step,
        CancellationToken cancellationToken)
    {
        try
        {
            await stepRepository.DeleteAsync(step.Id.Value, cancellationToken);
            return step;
        }
        catch (Exception exception)
        {
            return new UnhandledStepException(step.Id, exception);
        }
    }
}