using Application.Commands.RecipeComments;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class RecipeCommentErrorFactory
{
    public static ObjectResult ToObjectResult(this RecipeCommentException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                RecipeCommentAlreadyExistException => StatusCodes.Status409Conflict,
                RecipeCommentNotFoundException => StatusCodes.Status404NotFound,
                RecipeCommentRecipeNotFoundException => StatusCodes.Status404NotFound,
                UnhandledRecipeCommentException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("RecipeComment error handler not implemented")
            }
        };
    }
}