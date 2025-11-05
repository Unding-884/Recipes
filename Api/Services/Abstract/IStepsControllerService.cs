using Api.Dtos.Steps;
using LanguageExt;

namespace Api.Services.Abstract;

public interface IStepsControllerService
{
    Task<Option<StepDto>> Get(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<StepDto>> GetAll(CancellationToken cancellationToken);
    Task<IReadOnlyList<StepDto>> GetByRecipe(Guid recipeId, CancellationToken cancellationToken);
}