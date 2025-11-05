using Application.Commands.Steps;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class StepErrorFactory
{
    public static ObjectResult ToObjectResult(this StepException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                StepAlreadyExistException => StatusCodes.Status409Conflict,
                StepNotFoundException => StatusCodes.Status404NotFound,
                UnhandledStepException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Step error handler not implemented")
            }
        };
    }
}