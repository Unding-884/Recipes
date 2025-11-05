namespace Api.Dtos.Categories;

public record UpdateCategoryDto(
    Guid Id,
    string Name,
    string? Description);