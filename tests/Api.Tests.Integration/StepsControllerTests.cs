using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Steps;
using Domain.Entities;
using Domain.Ids;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using tests.Tests.Data;
using Xunit;

namespace tests.Api.Tests.Integration;

public class StepsControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private const string BaseRoute = "/steps";
    
    private readonly Category _testCategory;
    private readonly Recipe _testRecipe;
    private readonly Step _firstTestStep;
    private readonly Step _secondTestStep;

    public StepsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _testCategory = CategoriesData.FirstTestCategory();
        _testRecipe = RecipesData.FirstTestRecipe(_testCategory.Id);
        _firstTestStep = StepsData.FirstTestStep(_testRecipe.Id);
        _secondTestStep = StepsData.SecondTestStep(_testRecipe.Id);
    }

    public async Task InitializeAsync()
    {
        await Context.Categories.AddAsync(_testCategory);
        await Context.Recipes.AddAsync(_testRecipe);
        await Context.Steps.AddRangeAsync(_firstTestStep, _secondTestStep);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        Context.Steps.RemoveRange(Context.Steps);
        Context.Recipes.RemoveRange(Context.Recipes);
        Context.Categories.RemoveRange(Context.Categories);
        await SaveChangesAsync();
    }

    [Fact]
    public async Task ShouldGetEntityById()
    {
        var response = await Client.GetAsync($"{BaseRoute}/{_firstTestStep.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var stepDto = await response.ToResponseModel<StepDto>();
        stepDto.Id.Value.Should().Be(_firstTestStep.Id.Value);
        stepDto.StepNumber.Should().Be(_firstTestStep.StepNumber);
        stepDto.Instruction.Should().Be(_firstTestStep.Instruction);
    }

    [Fact]
    public async Task ShouldGetStepsByRecipe()
    {
        var response = await Client.GetAsync($"{BaseRoute}/recipe/{_testRecipe.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var steps = await response.ToResponseModel<List<StepDto>>();
        steps.Should().NotBeEmpty();
        steps.Should().HaveCountGreaterThanOrEqualTo(2);
        steps.Should().OnlyContain(s => s.RecipeId.Value == _testRecipe.Id.Value);
    }

    [Fact]
    public async Task ShouldCreateEntity()
    {
        var request = new CreateStepDto(
            _testRecipe.Id.Value,
            3,
            "New step instruction");

        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        response.IsSuccessStatusCode.Should().BeTrue();
        var stepDto = await response.ToResponseModel<StepDto>();
        stepDto.StepNumber.Should().Be(request.StepNumber);
        stepDto.Instruction.Should().Be(request.Instruction);

        var dbStep = await Context.Steps
            .FirstAsync(x => x.Id.Equals(new StepId(stepDto.Id.Value)));
        dbStep.StepNumber.Should().Be(request.StepNumber);
        dbStep.Instruction.Should().Be(request.Instruction);
    }

    [Fact]
    public async Task ShouldCreateEntityWithRelatedRecipe()
    {
        var newCategory = CategoriesData.ThirdTestCategory();
        var newRecipe = RecipesData.ChocolateCakeRecipe(newCategory.Id);
        await Context.Categories.AddAsync(newCategory);
        await Context.Recipes.AddAsync(newRecipe);
        await SaveChangesAsync();

        var request = new CreateStepDto(
            newRecipe.Id.Value,
            1,
            "First instruction for new recipe");

        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        response.IsSuccessStatusCode.Should().BeTrue();
        var stepDto = await response.ToResponseModel<StepDto>();

        var dbStep = await Context.Steps
            .Include(s => s.Recipe)
            .FirstAsync(x => x.Id.Equals(new StepId(stepDto.Id.Value)));
        dbStep.RecipeId.Should().Be(newRecipe.Id);
        dbStep.Recipe.Should().NotBeNull();
        dbStep.Recipe!.Id.Should().Be(newRecipe.Id);
    }

    [Fact]
    public async Task ShouldNotCreateEntityWithInvalidData()
    {
        var request = new CreateStepDto(
            _testRecipe.Id.Value,
            4,
            "");

        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldUpdateEntity()
    {
        var request = new UpdateStepDto(
            id: _firstTestStep.Id.Value,
            RecipeId: _testRecipe.Id.Value,
            StepNumber: 1,
            Instruction: "Updated instruction");

        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        response.IsSuccessStatusCode.Should().BeTrue();
        var stepDto = await response.ToResponseModel<StepDto>();
        stepDto.Instruction.Should().Be(request.Instruction);

        var updatedStep = await Context.Steps
            .AsNoTracking()
            .FirstAsync(x => x.Id.Equals(_firstTestStep.Id));
        updatedStep.Instruction.Should().Be(request.Instruction);
    }

    [Fact]
    public async Task ShouldNotUpdateWithInvalidData()
    {
        var request = new UpdateStepDto(
            id: _firstTestStep.Id.Value,
            RecipeId: _testRecipe.Id.Value,
            StepNumber: 1,
            Instruction: "");

        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldDeleteEntity()
    {
        var response = await Client.DeleteAsync($"{BaseRoute}/{_firstTestStep.Id.Value}");

        response.IsSuccessStatusCode.Should().BeTrue();

        var stepExists = await Context.Steps
            .AnyAsync(x => x.Id.Equals(_firstTestStep.Id));
        stepExists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenDeletingNonExistentEntity()
    {
        var nonExistentId = Guid.NewGuid();

        var response = await Client.DeleteAsync($"{BaseRoute}/{nonExistentId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldMaintainRecipeRelationshipAfterUpdate()
    {
        var request = new UpdateStepDto(
            id: _firstTestStep.Id.Value,
            RecipeId: _testRecipe.Id.Value,
            StepNumber: 1,
            Instruction: "Updated but same recipe");

        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        response.IsSuccessStatusCode.Should().BeTrue();

        var stepsForRecipe = await Context.Steps
            .AsNoTracking()
            .Where(s => s.RecipeId == _testRecipe.Id)
            .ToListAsync();
        stepsForRecipe.Should().Contain(s => s.Id == _firstTestStep.Id);
    }
}