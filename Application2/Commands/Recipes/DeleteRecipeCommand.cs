using Domain.Entities;
using LanguageExt;
using MediatR;

namespace Application.Commands.Recipes;

public class DeleteRecipeCommand : IRequest<Either<RecipeException, Recipe>>
{
    public Guid Id { get; set; }
}