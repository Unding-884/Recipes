using Api.Dtos.Categories;
using Api.Modules.Errors;
using Application.Commands.Categorys;
using Application.Common.Interfaces.Queries;
using Domain.Ids;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("categories")]
[ApiController]
public class CategoriesController(
    ICategoryQueries categoryQueries,
    ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetCategories(CancellationToken cancellationToken)
    {
        var categories = await categoryQueries.GetAllAsync(cancellationToken);

        return categories.Select(CategoryDto.FromDomainModel).ToList();
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> CreateCategory(
        [FromBody] CreateCategoryDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateCategoryCommand
        {
            Name = request.Name,
            Description = request.Description
        };

        var newCategory = await sender.Send(input, cancellationToken);

        return newCategory.Match<ActionResult<CategoryDto>>(
            c => CategoryDto.FromDomainModel(c),
            e => e.ToObjectResult());
    }

    [HttpPut]
    public async Task<ActionResult<CategoryDto>> UpdateCategory(
        [FromBody] UpdateCategoryDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateCategoryCommand
        {
            Id = request.Id,
            Name = request.Name,
            Description = request.Description
        };

        var updatedCategory = await sender.Send(input, cancellationToken);

        return updatedCategory.Match<ActionResult<CategoryDto>>(
            c => CategoryDto.FromDomainModel(c),
            e => e.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteCategory(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var input = new DeleteCategoryCommand
        {
            Id = new CategoryId(id)
        };

        await sender.Send(input, cancellationToken);

        return NoContent();
    }
}