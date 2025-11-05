using Domain.Entities;
using Domain.Ids;

namespace Api.Dtos.Steps;

public record UpdateStepDto(
    Guid id,
    Guid RecipeId,
    int StepNumber,
    string Instruction);