using Domain.Entities;
using LanguageExt;
using MediatR;

namespace Application.Commands.Categorys;

public record UpdateCategoryCommand : IRequest<Either<CategoryException, Category>>
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
}