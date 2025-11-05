namespace Api.Dtos.Steps;

public record CreateStepDto(
    Guid RecipeId,
    int StepNumber,
    string Instruction);