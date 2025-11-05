using Domain.Entities;
using Domain.Ids;

namespace Api.Dtos.Categories;

public record CategoryDto(
    CategoryId Id,
    string Name,
    string? Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt)
{
    public static CategoryDto FromDomainModel(Category category)=> new(
            category.Id,
            category.Name,
            category.Description,
            category.CreatedAt,
            category.UpdatedAt);
}