using Domain.Ids;

namespace Domain.Entities;

public class Step
{
    public StepId Id { get; private set; }
    public RecipeId RecipeId { get; private set; }
    public Recipe? Recipe { get; private set; }
    public int StepNumber { get; private set; }
    public string Instruction { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // for EF Core
    private Step()
    {
        Id = null!;
        RecipeId = null!;
        Instruction = null!;
    }

    private Step(StepId id, RecipeId recipeId, int stepNumber, string instruction)
    {
        Id = id;
        RecipeId = recipeId;
        StepNumber = stepNumber;
        Instruction = instruction;
        CreatedAt = DateTime.UtcNow;
    }

    public static Step New(StepId id, RecipeId recipeId, int stepNumber, string instruction)
    {
        return new Step(id, recipeId, stepNumber, instruction);
    }

    public void Update(string instruction, RecipeId? recipeId = null)
    {
        Instruction = instruction;
        if (recipeId != null)
        {
            RecipeId = recipeId;
        }
        UpdatedAt = DateTime.UtcNow;
    }
}

