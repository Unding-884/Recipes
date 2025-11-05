using Application.Commands.Steps;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Queries;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Handlers;

public class UpdateStepCommandHandler(
    IStepRepository stepRepository,
    IStepQueries stepQueries,
    IRecipeQueries recipeQueries) : IRequestHandler<UpdateStepCommand, Either<StepException, Step>>
{
    public async Task<Either<StepException, Step>> Handle(
        UpdateStepCommand request,
        CancellationToken cancellationToken)
    {
        var stepId = new StepId(request.Id);
        var step = await stepQueries.GetByIdAsync(stepId, cancellationToken);

        return await step.MatchAsync(
            s => CheckRecipeExists(request.RecipeId, cancellationToken)
                .BindAsync(_ => CheckDuplicates(s.Id, request.StepNumber, request.RecipeId, cancellationToken)
                    .BindAsync(_ => UpdateEntity(s, request, cancellationToken))),
            () => new StepNotFoundException(stepId));
    }

    private async Task<Either<StepException, Unit>> CheckRecipeExists(
        Guid recipeId,
        CancellationToken cancellationToken)
    {
        var recipe = await recipeQueries.GetByIdAsync(new RecipeId(recipeId), cancellationToken);

        return recipe.Match<Either<StepException, Unit>>(
            _ => Unit.Default,
            () => new StepRecipeNotFoundException(new StepId(Guid.Empty), new RecipeId(recipeId)));
    }

    private async Task<Either<StepException, Step>> UpdateEntity(
        Step step,
        UpdateStepCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var newRecipeId = new RecipeId(request.RecipeId);
            step.Update(request.Instruction, newRecipeId);
            return await stepRepository.UpdateAsync(step, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UnhandledStepException(step.Id, exception);
        }
    }

    private async Task<Either<StepException, Unit>> CheckDuplicates(
        StepId currentStepId,
        int stepNumber,
        Guid recipeId,
        CancellationToken cancellationToken)
    {
        var step = await stepRepository.GetByStepNumberAndRecipeIdAsync(stepNumber, recipeId, cancellationToken);

        return step.Match<Either<StepException, Unit>>(
            s => s.Id.Equals(currentStepId) ? Unit.Default : new StepAlreadyExistException(s.Id),
            () => Unit.Default);
    }
}