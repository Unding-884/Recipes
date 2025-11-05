using Api.Dtos.Steps;
using Api.Services.Abstract;
using Application.Common.Interfaces.Queries;
using LanguageExt;

namespace Api.Services.Implementation;

public class StepsControllerService(IStepQueries stepQueries) : IStepsControllerService
{
    public async Task<Option<StepDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var step = await stepQueries.GetByIdAsync(id, cancellationToken);
        return step != null 
            ? Option<StepDto>.Some(StepDto.FromDomainModel(step)) 
            : Option<StepDto>.None;
    }

    public async Task<IReadOnlyList<StepDto>> GetAll(CancellationToken cancellationToken)
    {
        var steps = await stepQueries.GetAllAsync(cancellationToken);
        return steps.Select(StepDto.FromDomainModel).ToList();
    }

    public async Task<IReadOnlyList<StepDto>> GetByRecipe(Guid recipeId, CancellationToken cancellationToken)
    {
        var steps = await stepQueries.GetByRecipeIdAsync(recipeId, cancellationToken);
        return steps.Select(StepDto.FromDomainModel).ToList();
    }
}