using Api.Dtos.RecipeComments;
using Api.Services.Abstract;
using Application.Common.Interfaces.Queries;
using Domain.Ids;
using LanguageExt;

namespace Api.Services.Implementation;

public class RecipeCommentsControllerService(IRecipeCommentQueries recipeCommentQueries) 
    : IRecipeCommentsControllerService
{
    public async Task<Option<RecipeCommentDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var recipeComment = await recipeCommentQueries.GetByIdAsync(
            new RecipeCommentId(id), 
            cancellationToken);
        
        return recipeComment.Match(
            rc => Option<RecipeCommentDto>.Some(RecipeCommentDto.FromDomainModel(rc)),
            () => Option<RecipeCommentDto>.None);
    }

    public async Task<IReadOnlyList<RecipeCommentDto>> GetAll(CancellationToken cancellationToken)
    {
        var recipeComments = await recipeCommentQueries.GetAllAsync(cancellationToken);
        return recipeComments.Select(RecipeCommentDto.FromDomainModel).ToList();
    }

    public async Task<IReadOnlyList<RecipeCommentDto>> GetByRecipe(Guid recipeId, CancellationToken cancellationToken)
    {
        var recipeComments = await recipeCommentQueries.GetByRecipeIdAsync(
            new RecipeId(recipeId), 
            cancellationToken);
        return recipeComments.Select(RecipeCommentDto.FromDomainModel).ToList();
    }
}