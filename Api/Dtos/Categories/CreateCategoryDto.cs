using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.Categories;

public record CreateCategoryDto(
    string Name,
    string? Description);