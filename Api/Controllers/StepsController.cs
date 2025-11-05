using Api.Dtos.Steps;
using Api.Modules.Errors;
using Api.Services.Abstract;
using Application.Commands.Steps;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("steps")]
public class StepsController(
    ISender sender,
    IStepsControllerService controllerService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StepDto>>> GetAll(CancellationToken cancellationToken)
    {
        var steps = await controllerService.GetAll(cancellationToken);
        return Ok(steps);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StepDto>> Get(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var entity = await controllerService.Get(id, cancellationToken);

        return entity.Match<ActionResult<StepDto>>(
            e => e,
            () => NotFound());
    }

    [HttpGet("recipe/{recipeId:guid}")]
    public async Task<ActionResult<IReadOnlyList<StepDto>>> GetByRecipe(
        [FromRoute] Guid recipeId,
        CancellationToken cancellationToken)
    {
        var steps = await controllerService.GetByRecipe(recipeId, cancellationToken);
        return Ok(steps);
    }

    [HttpPost]
    public async Task<ActionResult<StepDto>> Create(
        [FromBody] CreateStepDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateStepCommand
        {
            RecipeId = request.RecipeId,
            StepNumber = request.StepNumber,
            Instruction = request.Instruction
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<StepDto>>(
            step => CreatedAtAction(nameof(Get), new { id = step.Id.Value }, StepDto.FromDomainModel(step)),
            error => error.ToObjectResult());
    }

    [HttpPut]
    public async Task<ActionResult<StepDto>> Update(
        [FromBody] UpdateStepDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateStepCommand
        {
            Id = request.id,
            RecipeId = request.RecipeId,
            StepNumber = request.StepNumber,
            Instruction = request.Instruction
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<StepDto>>(
            step => StepDto.FromDomainModel(step),
            error => error.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<StepDto>> Delete(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var input = new DeleteStepCommand { Id = id };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<StepDto>>(
            step => StepDto.FromDomainModel(step),
            error => error.ToObjectResult());
    }
}