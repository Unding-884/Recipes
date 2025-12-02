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
    
    private readonly Category TestCategory;
    private readonly Recipe TestRecipe;
    private readonly Step FirstTestStep;
    private readonly Step SecondTestStep;

    public StepsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        TestCategory = CategoriesData.FirstTestCategory();
        TestRecipe = RecipesData.SecondTestRecipe(TestCategory.Id);
        FirstTestStep = StepsData.FirstTestStep(TestRecipe.Id);
        SecondTestStep = StepsData.SecondTestStep(TestRecipe.Id);
    }

    public async Task InitializeAsync()
    {
        await Context.Categories.AddAsync(TestCategory);
        await Context.Recipes.AddAsync(TestRecipe);
        await Context.Steps.AddRangeAsync(FirstTestStep, SecondTestStep);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        Context.Steps.RemoveRange(Context.Steps);
        Context.Recipes.RemoveRange(Context.Recipes);
        Context.CategoryRecipes.RemoveRange(Context.CategoryRecipes);
        Context.Categories.RemoveRange(Context.Categories);
        await SaveChangesAsync();
    }

    [Fact]
    public async Task ShouldGetEntityById()
    {
        var response = await Client.GetAsync($"{BaseRoute}/{FirstTestStep.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var stepDto = await response.ToResponseModel<StepDto>();
        stepDto.Id.Value.Should().Be(FirstTestStep.Id.Value);
        stepDto.StepNumber.Should().Be(FirstTestStep.StepNumber);
        stepDto.Instruction.Should().Be(FirstTestStep.Instruction);
    }

    [Fact]
    public async Task ShouldGetStepsByRecipe()
    {
        var response = await Client.GetAsync($"{BaseRoute}/recipe/{TestRecipe.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var steps = await response.ToResponseModel<List<StepDto>>();
        steps.Should().NotBeEmpty();
        steps.Should().HaveCountGreaterThanOrEqualTo(2);
        steps.Should().OnlyContain(s => s.RecipeId.Value == TestRecipe.Id.Value);
    }

    [Fact]
    public async Task ShouldCreateEntity()
    {
        var request = new CreateStepDto(
            TestRecipe.Id.Value,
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
        var newRecipe = RecipesData.ThirdTestRecipe(newCategory.Id);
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
            TestRecipe.Id.Value,
            4,
            "");

        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldUpdateEntity()
    {
        var request = new UpdateStepDto(
            id: FirstTestStep.Id.Value,
            RecipeId: TestRecipe.Id.Value,
            StepNumber: 1,
            Instruction: "Updated instruction");

        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        response.IsSuccessStatusCode.Should().BeTrue();
        var stepDto = await response.ToResponseModel<StepDto>();
        stepDto.Instruction.Should().Be(request.Instruction);

        var updatedStep = await Context.Steps
            .AsNoTracking()
            .FirstAsync(x => x.Id.Equals(FirstTestStep.Id));
        updatedStep.Instruction.Should().Be(request.Instruction);
    }

    [Fact]
    public async Task ShouldNotUpdateWithInvalidData()
    {
        var request = new UpdateStepDto(
            id: FirstTestStep.Id.Value,
            RecipeId: TestRecipe.Id.Value,
            StepNumber: 1,
            Instruction: "");

        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldDeleteEntity()
    {
        var response = await Client.DeleteAsync($"{BaseRoute}/{FirstTestStep.Id.Value}");

        response.IsSuccessStatusCode.Should().BeTrue();

        var stepExists = await Context.Steps
            .AnyAsync(x => x.Id.Equals(FirstTestStep.Id));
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
            id: FirstTestStep.Id.Value,
            RecipeId: TestRecipe.Id.Value,
            StepNumber: 1,
            Instruction: "Updated but same recipe");

        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        response.IsSuccessStatusCode.Should().BeTrue();

        var stepsForRecipe = await Context.Steps
            .AsNoTracking()
            .Where(s => s.RecipeId == TestRecipe.Id)
            .ToListAsync();
        stepsForRecipe.Should().Contain(s => s.Id == FirstTestStep.Id);
    }
}