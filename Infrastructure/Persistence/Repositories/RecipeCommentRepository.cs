using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class RecipeCommentRepository(ApplicationDbContext context) : IRecipeCommentRepository, IRecipeCommentQueries
{
    public async Task<RecipeComment> AddAsync(RecipeComment entity, CancellationToken cancellationToken)
    {
        await context.RecipeComments.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return entity;
    }

    public async Task<RecipeComment> UpdateAsync(RecipeComment entity, CancellationToken cancellationToken)
    {
        context.RecipeComments.Update(entity);
        await context.SaveChangesAsync(cancellationToken);

        return entity;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var recipeCommentId = new RecipeCommentId(id);
        var recipeComment = await context.RecipeComments.FindAsync(new object[] { recipeCommentId }, cancellationToken);
        if (recipeComment != null)
        {
            context.RecipeComments.Remove(recipeComment);
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<Option<RecipeComment>> GetByIdAsync(RecipeCommentId id, CancellationToken cancellationToken)
    {
        var entity = await context.RecipeComments
            .Include(x => x.Recipe)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<RecipeComment>.None;
    }

    public async Task<IReadOnlyList<RecipeComment>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.RecipeComments
            .Include(x => x.Recipe)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RecipeComment>> GetByRecipeIdAsync(RecipeId recipeId, CancellationToken cancellationToken)
    {
        return await context.RecipeComments
            .Include(x => x.Recipe)
            .AsNoTracking()
            .Where(x => x.RecipeId == recipeId)
            .ToListAsync(cancellationToken);
    }
}
