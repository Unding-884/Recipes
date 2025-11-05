using Application.Commands.Categorys;
using Domain.Entities;
using LanguageExt;
using MediatR;

namespace Application.Commands.Categorys;

public record CreateCategoryCommand : IRequest<Either<CategoryException, Category>>
{
    public required string Name { get; init; }
    public string? Description { get; init; }
}