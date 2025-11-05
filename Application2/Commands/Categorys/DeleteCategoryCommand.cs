using Domain.Ids;
using MediatR;

namespace Application.Commands.Categorys;

public record DeleteCategoryCommand : IRequest
{
    public required CategoryId Id { get; init; }
}