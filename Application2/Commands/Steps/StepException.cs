using Domain.Ids;

namespace Application.Commands.Steps;

public abstract class StepException(StepId stepId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public StepId StepId { get; } = stepId;
}

public class StepAlreadyExistException(StepId stepId) 
    : StepException(stepId, $"Step already exists under id {stepId}");

public class StepNotFoundException(StepId stepId) 
    : StepException(stepId, $"Step not found under id {stepId}");

public class StepRecipeNotFoundException(StepId stepId, RecipeId recipeId) 
    : StepException(stepId, $"Recipe with id {recipeId} not found for step {stepId}");

public class UnhandledStepException(StepId stepId, Exception? innerException = null)
    : StepException(stepId, "Unexpected error occurred", innerException);