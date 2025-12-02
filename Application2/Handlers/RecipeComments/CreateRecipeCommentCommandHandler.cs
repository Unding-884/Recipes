using Application.Commands.RecipeComments;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Queries;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Handlers;

public class CreateRecipeCommentCommandHandler(
    IRecipeCommentRepository recipeCommentRepository,
    IRecipeQueries recipeQueries)
    : IRequestHandler<CreateRecipeCommentCommand, Either<RecipeCommentException, RecipeComment>>
{
    public async Task<Either<RecipeCommentException, RecipeComment>> Handle(
        CreateRecipeCommentCommand request,
        CancellationToken cancellationToken)
    {
        return await CheckRecipeExists(request.RecipeId, cancellationToken)
            .BindAsync(_ => CreateEntity(request, cancellationToken));
    }

    private async Task<Either<RecipeCommentException, Unit>> CheckRecipeExists(
        Guid recipeId,
        CancellationToken cancellationToken)
    {
        var recipe = await recipeQueries.GetByIdAsync(new RecipeId(recipeId), cancellationToken);

        return recipe.Match<Either<RecipeCommentException, Unit>>(
            _ => Unit.Default,
            () => new RecipeCommentRecipeNotFoundException(RecipeCommentId.Empty(), new RecipeId(recipeId)));
    }

    private async Task<Either<RecipeCommentException, RecipeComment>> CreateEntity(
        CreateRecipeCommentCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var recipeComment = await recipeCommentRepository.AddAsync(
                RecipeComment.New(
                    RecipeCommentId.New(),
                    new RecipeId(request.RecipeId),
                    request.Title,
                    request.Content),
                cancellationToken);

            return recipeComment;
        }
        catch (Exception exception)
        {
            return new UnhandledRecipeCommentException(RecipeCommentId.Empty(), exception);
        }
    }
}