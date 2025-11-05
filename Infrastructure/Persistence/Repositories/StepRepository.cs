using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Ids;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class StepRepository(ApplicationDbContext context) : IStepRepository, IStepQueries
{
    public async Task<Step> AddAsync(Step step, CancellationToken cancellationToken)
    {
        await context.Steps.AddAsync(step, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return step;
    }

    public async Task<Step> UpdateAsync(Step step, CancellationToken cancellationToken)
    {
        context.Steps.Update(step);
        await context.SaveChangesAsync(cancellationToken);

        return step;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var stepId = new StepId(id);
        var step = await context.Steps.FindAsync(new object[] { stepId }, cancellationToken);
        if (step != null)
        {
            context.Steps.Remove(step);
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<Option<Step>> GetByStepNumberAndRecipeIdAsync(int stepNumber, Guid recipeId, CancellationToken cancellationToken)
    {
        var entity = await context.Steps
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.StepNumber == stepNumber && x.RecipeId == new RecipeId(recipeId), cancellationToken);

        return entity ?? Option<Step>.None;
    }

    public async Task<Option<Step>> GetByIdAsync(StepId id, CancellationToken cancellationToken)
    {
        var entity = await context.Steps
            .Include(x => x.Recipe)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Step>.None;
    }

    public async Task<Step?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await context.Steps
            .Include(x => x.Recipe)
            .FirstOrDefaultAsync(x => x.Id == new StepId(id), cancellationToken);
    }

    public async Task<IReadOnlyList<Step>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.Steps
            .Include(x => x.Recipe)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Step>> GetByRecipeIdAsync(Guid recipeId, CancellationToken cancellationToken)
    {
        return await context.Steps
            .Include(x => x.Recipe)
            .AsNoTracking()
            .Where(x => x.RecipeId == new RecipeId(recipeId))
            .OrderBy(x => x.StepNumber)
            .ToListAsync(cancellationToken);
    }
}