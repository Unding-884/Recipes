using Application.Commands.Recipes;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class RecipeErrorFactory
{
    public static ObjectResult ToObjectResult(this RecipeException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                RecipeAlreadyExistException => StatusCodes.Status409Conflict,
                RecipeNotFoundException => StatusCodes.Status404NotFound,
                RecipeCategoriesNotFoundException => StatusCodes.Status404NotFound,
                UnhandledRecipeException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Recipe error handler not implemented")
            }
        };
    }
}