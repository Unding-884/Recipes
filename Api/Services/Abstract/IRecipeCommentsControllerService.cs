using Api.Dtos.RecipeComments;
using LanguageExt;

namespace Api.Services.Abstract;

public interface IRecipeCommentsControllerService
{
    Task<Option<RecipeCommentDto>> Get(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<RecipeCommentDto>> GetAll(CancellationToken cancellationToken);
    Task<IReadOnlyList<RecipeCommentDto>> GetByRecipe(Guid recipeId, CancellationToken cancellationToken);
}