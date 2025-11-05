using Application.Commands.Ingredients;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class IngredientErrorFactory
{
    public static ObjectResult ToObjectResult(this IngredientException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                IngredientAlreadyExistException => StatusCodes.Status409Conflict,
                IngredientNotFoundException => StatusCodes.Status404NotFound,
                UnhandledIngredientException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Ingredient error handler not implemented")
            }
        };
    }
}