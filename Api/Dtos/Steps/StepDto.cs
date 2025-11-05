using Domain.Entities;
using Domain.Ids;

namespace Api.Dtos.Steps;

public record StepDto(
    StepId Id,
    RecipeId RecipeId,
    int StepNumber,
    string Instruction,
    DateTime CreatedAt,
    DateTime? UpdatedAt)
{
    public static StepDto FromDomainModel(Step step)
    {
        return new StepDto(
            step.Id,
            step.RecipeId,
            step.StepNumber,
            step.Instruction,
            step.CreatedAt,
            step.UpdatedAt);
    }
}