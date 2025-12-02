using Api.Dtos.RecipeComments;
using Api.Modules.Errors;
using Api.Services.Abstract;
using Application.Commands.RecipeComments;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("recipe-comments")]
public class RecipeCommentsController(
    ISender sender,
    IRecipeCommentsControllerService controllerService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RecipeCommentDto>>> GetAll(CancellationToken cancellationToken)
    {
        var recipeComments = await controllerService.GetAll(cancellationToken);
        return Ok(recipeComments);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RecipeCommentDto>> Get(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var entity = await controllerService.Get(id, cancellationToken);

        return entity.Match<ActionResult<RecipeCommentDto>>(
            e => e,
            () => NotFound());
    }

    [HttpGet("recipe/{recipeId:guid}")]
    public async Task<ActionResult<IReadOnlyList<RecipeCommentDto>>> GetByRecipe(
        [FromRoute] Guid recipeId,
        CancellationToken cancellationToken)
    {
        var recipeComments = await controllerService.GetByRecipe(recipeId, cancellationToken);
        return Ok(recipeComments);
    }

    [HttpPost]
    public async Task<ActionResult<RecipeCommentDto>> Create(
        [FromBody] CreateRecipeCommentDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateRecipeCommentCommand
        {
            RecipeId = request.RecipeId,
            Title = request.Title,
            Content = request.Content
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<RecipeCommentDto>>(
            recipeComment => CreatedAtAction(
                nameof(Get), 
                new { id = recipeComment.Id.Value }, 
                RecipeCommentDto.FromDomainModel(recipeComment)),
            error => error.ToObjectResult());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<RecipeCommentDto>> Update(
        [FromBody] UpdateRecipeCommentDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateRecipeCommentCommand
        {
            Id = request.Id,
            RecipeId = request.RecipeId,
            Title = request.Title,
            Content = request.Content
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<RecipeCommentDto>>(
            recipeComment => RecipeCommentDto.FromDomainModel(recipeComment),
            error => error.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var input = new DeleteRecipeCommentCommand { Id = id };

        await sender.Send(input, cancellationToken);

        return NoContent();
    }
}