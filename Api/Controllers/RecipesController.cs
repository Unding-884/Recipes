using Api.Dtos.Recipes;
using Api.Modules.Errors;
using Api.Services.Abstract;
using Application.Commands.Recipes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("recipes")]
public class RecipesController(
    ISender sender,
    IRecipesControllerService controllerService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RecipeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var recipes = await controllerService.GetAll(cancellationToken);
        return Ok(recipes);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RecipeDto>> Get(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var entity = await controllerService.Get(id, cancellationToken);

        return entity.Match<ActionResult<RecipeDto>>(
            e => e,
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<RecipeDto>> Create(
        [FromBody] CreateRecipeDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateRecipeCommand
        {
            Title = request.Title,
            Description = request.Description,
            Difficulty = request.Difficulty,
            PreparationTime = request.PreparationTime,
            CategoryId = request.CategoryId
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<RecipeDto>>(
            recipe => CreatedAtAction(nameof(Get), new { id = recipe.Id.Value }, RecipeDto.FromDomainModel(recipe)),
            error => error.ToObjectResult());
    }

    [HttpPut]
    public async Task<ActionResult<RecipeDto>> Update(
        [FromBody] UpdateRecipeDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateRecipeCommand
        {
            Id = request.Id,
            Title = request.Title,
            Description = request.Description,
            Difficulty = request.Difficulty,
            PreparationTime = request.PreparationTime,
            CategoryId = request.CategoryId
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<RecipeDto>>(
            recipe => RecipeDto.FromDomainModel(recipe),
            error => error.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<RecipeDto>> Delete(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var input = new DeleteRecipeCommand { Id = id };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<RecipeDto>>(
            recipe => RecipeDto.FromDomainModel(recipe),
            error => error.ToObjectResult());
    }
}
