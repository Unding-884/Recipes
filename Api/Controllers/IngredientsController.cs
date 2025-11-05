using Api.Dtos.Ingredients;
using Api.Modules.Errors;
using Api.Services.Abstract;
using Application.Commands;
using Application.Commands.Ingredients;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("ingredients")]
public class IngredientsController(
    ISender sender,
    IIngredientsControllerService controllerService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<IngredientDto>>> GetAll(CancellationToken cancellationToken)
    {
        var ingredients = await controllerService.GetAll(cancellationToken);
        return Ok(ingredients);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<IngredientDto>> Get(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var entity = await controllerService.Get(id, cancellationToken);

        return entity.Match<ActionResult<IngredientDto>>(
            e => e,
            () => NotFound());
    }

    [HttpGet("recipe/{recipeId:guid}")]
    public async Task<ActionResult<IReadOnlyList<IngredientDto>>> GetByRecipe(
        [FromRoute] Guid recipeId,
        CancellationToken cancellationToken)
    {
        var ingredients = await controllerService.GetByRecipe(recipeId, cancellationToken);
        return Ok(ingredients);
    }

    [HttpPost]
    public async Task<ActionResult<IngredientDto>> Create(
        [FromBody] CreateIngredientDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateIngredientCommand
        {
            RecipeId = request.RecipeId,
            Name = request.Name,
            Quantity = request.Quantity
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<IngredientDto>>(
            ingredient => CreatedAtAction(nameof(Get), new { id = ingredient.Id }, IngredientDto.FromDomainModel(ingredient)),
            error => error.ToObjectResult());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<IngredientDto>> Update(
        [FromRoute] Guid id,
        [FromBody] UpdateIngredientDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateIngredientCommand
        {
            Id = id,
            RecipeId = request.RecipeId,
            Name = request.Name,
            Quantity = request.Quantity
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<IngredientDto>>(
            ingredient => IngredientDto.FromDomainModel(ingredient),
            error => error.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var input = new DeleteIngredientCommand { Id = id };

        await sender.Send(input, cancellationToken);

        return NoContent();
    }
}