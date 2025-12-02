using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Recipes;
using Domain.Entities;
using Domain.Ids;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Xunit;

namespace tests.Api.Tests.Integration;

public class RecipesControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private const string BaseRoute = "/recipes";
    
    private Category _firstCategory = null!;
    private Category _secondCategory = null!;
    private Recipe _testRecipe = null!;

    public RecipesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
    }

    public async Task InitializeAsync()
    {
        // Create test categories
        _firstCategory = Category.New(CategoryId.New(), "Italian", "Italian Cuisine");
        _secondCategory = Category.New(CategoryId.New(), "Vegetarian", "Vegetarian Dishes");
        
        await Context.Categories.AddRangeAsync(_firstCategory, _secondCategory);

        // Create test recipe with multiple categories
        var recipeId = RecipeId.New();
        var categoryRecipes = new[]
        {
            CategoryRecipe.New(_firstCategory.Id, recipeId),
            CategoryRecipe.New(_secondCategory.Id, recipeId)
        };

        _testRecipe = Recipe.New(
            recipeId,
            "Pasta Primavera",
            "Delicious vegetarian pasta dish",
            DifficultyLevel.Medium,
            45,
            categoryRecipes);

        await Context.Recipes.AddAsync(_testRecipe);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        Context.Recipes.RemoveRange(Context.Recipes);
        Context.CategoryRecipes.RemoveRange(Context.CategoryRecipes);
        Context.Categories.RemoveRange(Context.Categories);
        await SaveChangesAsync();
    }

    [Fact]
    public async Task ShouldGetAllRecipes()
    {
        // Arrange

        // Act
        var response = await Client.GetAsync(BaseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var recipes = await response.ToResponseModel<List<RecipeDto>>();
        recipes.Should().NotBeEmpty();
        recipes.Should().HaveCountGreaterThanOrEqualTo(1);
    }

    [Fact]
    public async Task ShouldGetRecipeById()
    {
        // Arrange

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{_testRecipe.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var recipe = await response.ToResponseModel<RecipeDto>();
        recipe.Id.Should().Be(_testRecipe.Id);
        recipe.Title.Should().Be(_testRecipe.Title);
        recipe.Categories.Should().HaveCount(2);
        recipe.Categories.Should().Contain(_firstCategory.Id);
        recipe.Categories.Should().Contain(_secondCategory.Id);
    }

    [Fact]
    public async Task ShouldCreateRecipeWithMultipleCategories()
    {
        // Arrange
        var request = new CreateRecipeDto(
            "Margherita Pizza",
            "Classic Italian pizza",
            DifficultyLevel.Easy,
            30,
            new List<Guid> { _firstCategory.Id.Value, _secondCategory.Id.Value });

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var recipeDto = await response.ToResponseModel<RecipeDto>();
        recipeDto.Title.Should().Be(request.Title);
        recipeDto.Categories.Should().HaveCount(2);

        var dbRecipe = await Context.Recipes
            .Include(r => r.Categories)
            .FirstAsync(x => x.Id.Equals(new RecipeId(recipeDto.Id.Value)));
        dbRecipe.Title.Should().Be(request.Title);
        dbRecipe.Categories.Should().HaveCount(2);
    }

    [Fact]
    public async Task ShouldNotCreateRecipeWithInvalidCategories()
    {
        // Arrange
        var nonExistentCategoryId = Guid.NewGuid();
        var request = new CreateRecipeDto(
            "Test Recipe",
            "Test Description",
            DifficultyLevel.Easy,
            20,
            new List<Guid> { nonExistentCategoryId });

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldNotCreateRecipeWithEmptyCategories()
    {
        // Arrange
        var request = new CreateRecipeDto(
            "Test Recipe",
            "Test Description",
            DifficultyLevel.Easy,
            20,
            new List<Guid>());

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldUpdateRecipeCategories()
    {
        // Arrange
        var request = new UpdateRecipeDto(
            _testRecipe.Id.Value,
            "Updated Pasta",
            "Updated description",
            DifficultyLevel.Hard,
            60,
            new List<Guid> { _firstCategory.Id.Value });

        // Act
        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var recipeDto = await response.ToResponseModel<RecipeDto>();
        recipeDto.Categories.Should().HaveCount(1);
        recipeDto.Categories.Should().Contain(_firstCategory.Id);

        var updatedRecipe = await Context.Recipes
            .Include(r => r.Categories)
            .AsNoTracking()
            .FirstAsync(x => x.Id.Equals(_testRecipe.Id));
        updatedRecipe.Categories.Should().HaveCount(1);
        updatedRecipe.Categories.First().CategoryId.Should().Be(_firstCategory.Id);
    }

    [Fact]
    public async Task ShouldDeleteRecipe()
    {
        // Arrange

        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{_testRecipe.Id.Value}");

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var recipeExists = await Context.Recipes
            .AnyAsync(x => x.Id.Equals(_testRecipe.Id));
        recipeExists.Should().BeFalse();

        var categoryRecipesExist = await Context.CategoryRecipes
            .AnyAsync(cr => cr.RecipeId.Equals(_testRecipe.Id));
        categoryRecipesExist.Should().BeFalse();
    }
}