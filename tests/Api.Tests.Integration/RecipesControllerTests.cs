using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Recipes;
using Domain.Entities;
using Domain.Ids;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using tests.Tests.Data;
using Xunit;

namespace tests.Api.Tests.Integration;

public class RecipesControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private const string BaseRoute = "/recipes";
    
    private readonly Category _testCategory;
    private readonly Recipe _firstTestRecipe;
    private readonly Recipe _secondTestRecipe;

    public RecipesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _testCategory = CategoriesData.FirstTestCategory();
        _firstTestRecipe = RecipesData.FirstTestRecipe(_testCategory.Id);
        _secondTestRecipe = RecipesData.SecondTestRecipe(_testCategory.Id);
    }

    public async Task InitializeAsync()
    {
        await Context.Categories.AddAsync(_testCategory);
        await Context.Recipes.AddRangeAsync(_firstTestRecipe, _secondTestRecipe);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        Context.Recipes.RemoveRange(Context.Recipes);
        Context.Categories.RemoveRange(Context.Categories);
        await SaveChangesAsync();
    }

    [Fact]
    public async Task ShouldGetEntityById()
    {
        var response = await Client.GetAsync($"{BaseRoute}/{_firstTestRecipe.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var recipeDto = await response.ToResponseModel<RecipeDto>();
        recipeDto.Id.Should().Be(_firstTestRecipe.Id);
        recipeDto.Title.Should().Be(_firstTestRecipe.Title);
        recipeDto.Description.Should().Be(_firstTestRecipe.Description);
    }

    [Fact]
    public async Task ShouldGetAllRecipes()
    {
        var response = await Client.GetAsync(BaseRoute);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var recipes = await response.ToResponseModel<List<RecipeDto>>();
        recipes.Should().NotBeEmpty();
        recipes.Should().HaveCountGreaterThanOrEqualTo(2);
    }

    [Fact]
    public async Task ShouldCreateEntity()
    {
        var request = new CreateRecipeDto(
            "New Recipe",
            "New Description",
            DifficultyLevel.Medium,
            60,
            _testCategory.Id.Value);

        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        response.IsSuccessStatusCode.Should().BeTrue();
        var recipeDto = await response.ToResponseModel<RecipeDto>();
        recipeDto.Title.Should().Be(request.Title);
        recipeDto.Description.Should().Be(request.Description);

        var dbRecipe = await Context.Recipes
            .FirstAsync(x => x.Id.Equals(new RecipeId(recipeDto.Id.Value)));
        dbRecipe.Title.Should().Be(request.Title);
        dbRecipe.Description.Should().Be(request.Description);
        dbRecipe.Difficulty.Should().Be(request.Difficulty);
        dbRecipe.PreparationTime.Should().Be(request.PreparationTime);
    }

    [Fact]
    public async Task ShouldCreateEntityWithRelatedCategory()
    {
        var newCategory = CategoriesData.ThirdTestCategory();
        await Context.Categories.AddAsync(newCategory);
        await SaveChangesAsync();

        var request = new CreateRecipeDto(
            "Recipe with new category",
            "Description",
            DifficultyLevel.Easy,
            30,
            newCategory.Id.Value);

        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        response.IsSuccessStatusCode.Should().BeTrue();
        var recipeDto = await response.ToResponseModel<RecipeDto>();

        var dbRecipe = await Context.Recipes
            .Include(r => r.Category)
            .FirstAsync(x => x.Id.Equals(new RecipeId(recipeDto.Id.Value)));
        dbRecipe.CategoryId.Should().Be(newCategory.Id);
        dbRecipe.Category.Should().NotBeNull();
        dbRecipe.Category!.Id.Should().Be(newCategory.Id);
    }

    [Fact]
    public async Task ShouldNotCreateEntityWithInvalidData()
    {
        var request = new CreateRecipeDto(
            "",
            "Description",
            DifficultyLevel.Easy,
            30,
            _testCategory.Id.Value);

        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldUpdateEntity()
    {
        var request = new UpdateRecipeDto(
            Id: _firstTestRecipe.Id.Value,
            Title: "Updated Recipe",
            Description: "Updated Description",
            Difficulty: DifficultyLevel.Hard,
            PreparationTime: 90,
            CategoryId: _testCategory.Id);

        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        response.IsSuccessStatusCode.Should().BeTrue();
        var recipeDto = await response.ToResponseModel<RecipeDto>();
        recipeDto.Title.Should().Be(request.Title);

        var updatedRecipe = await Context.Recipes
            .AsNoTracking()
            .FirstAsync(x => x.Id.Equals(_firstTestRecipe.Id));
        updatedRecipe.Title.Should().Be(request.Title);
        updatedRecipe.Description.Should().Be(request.Description);
        updatedRecipe.Difficulty.Should().Be(request.Difficulty);
    }

    [Fact]
    public async Task ShouldNotUpdateWithInvalidData()
    {
        var request = new UpdateRecipeDto(
            Id: _firstTestRecipe.Id.Value,
            Title: "",
            Description: "Description",
            Difficulty: DifficultyLevel.Easy,
            PreparationTime: 30,
            CategoryId: _testCategory.Id);

        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenUpdatingNonExistentEntity()
    {
        var nonExistentId = Guid.NewGuid();
        var request = new UpdateRecipeDto(
            nonExistentId,
            "Name",
            "Description",
            DifficultyLevel.Easy,
            30,
            _testCategory.Id);

        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteEntity()
    {
        var response = await Client.DeleteAsync($"{BaseRoute}/{_firstTestRecipe.Id.Value}");

        response.IsSuccessStatusCode.Should().BeTrue();

        var recipeExists = await Context.Recipes
            .AnyAsync(x => x.Id.Equals(_firstTestRecipe.Id));
        recipeExists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenDeletingNonExistentEntity()
    {
        var nonExistentId = Guid.NewGuid();

        var response = await Client.DeleteAsync($"{BaseRoute}/{nonExistentId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldGetRecipeWithAllRelatedData()
    {
        var category = CategoriesData.ThirdTestCategory();
        var recipe = RecipesData.ChocolateCakeRecipe(category.Id);
        var ingredient = IngredientsData.FlourIngredient(recipe.Id);
        var step = StepsData.PreheatOvenStep(recipe.Id);

        await Context.Categories.AddAsync(category);
        await Context.Recipes.AddAsync(recipe);
        await Context.Ingredients.AddAsync(ingredient);
        await Context.Steps.AddAsync(step);
        await SaveChangesAsync();

        var response = await Client.GetAsync($"{BaseRoute}/{recipe.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dbRecipe = await Context.Recipes
            .Include(r => r.Category)
            .Include(r => r.Ingredients)
            .Include(r => r.Steps)
            .AsNoTracking()
            .FirstAsync(x => x.Id.Equals(recipe.Id));
        
        dbRecipe.Category.Should().NotBeNull();
        dbRecipe.Category!.Id.Should().Be(category.Id);
        dbRecipe.Ingredients.Should().HaveCount(1);
        dbRecipe.Ingredients.Should().Contain(i => i.Id == ingredient.Id);
        dbRecipe.Steps.Should().HaveCount(1);
        dbRecipe.Steps.Should().Contain(s => s.Id == step.Id);
    }
}