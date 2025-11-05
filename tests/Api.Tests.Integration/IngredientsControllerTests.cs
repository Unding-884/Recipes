using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Ingredients;
using Domain.Entities;
using Domain.Ids;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using tests.Tests.Data;
using Xunit;

namespace tests.Api.Tests.Integration;

public class IngredientsControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private const string BaseRoute = "/ingredients";
    
    private readonly Category _testCategory;
    private readonly Recipe _testRecipe;
    private readonly Ingredient _firstTestIngredient;
    private readonly Ingredient _secondTestIngredient;

    public IngredientsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _testCategory = CategoriesData.FirstTestCategory();
        _testRecipe = RecipesData.FirstTestRecipe(_testCategory.Id);
        _firstTestIngredient = IngredientsData.FirstTestIngredient(_testRecipe.Id);
        _secondTestIngredient = IngredientsData.SecondTestIngredient(_testRecipe.Id);
    }

    public async Task InitializeAsync()
    {
        await Context.Categories.AddAsync(_testCategory);
        await Context.Recipes.AddAsync(_testRecipe);
        await Context.Ingredients.AddRangeAsync(_firstTestIngredient, _secondTestIngredient);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        Context.Ingredients.RemoveRange(Context.Ingredients);
        Context.Recipes.RemoveRange(Context.Recipes);
        Context.Categories.RemoveRange(Context.Categories);
        await SaveChangesAsync();
    }

    [Fact]
    public async Task ShouldGetEntityById()
    {
        var response = await Client.GetAsync($"{BaseRoute}/{_firstTestIngredient.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var ingredientDto = await response.ToResponseModel<IngredientDto>();
        ingredientDto.Id.Should().Be(_firstTestIngredient.Id);
        ingredientDto.Name.Should().Be(_firstTestIngredient.Name);
        ingredientDto.Quantity.Should().Be(_firstTestIngredient.Quantity);
    }

    [Fact]
    public async Task ShouldGetIngredientsByRecipe()
    {
        var response = await Client.GetAsync($"{BaseRoute}/recipe/{_testRecipe.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var ingredients = await response.ToResponseModel<List<IngredientDto>>();
        ingredients.Should().NotBeEmpty();
        ingredients.Should().HaveCountGreaterThanOrEqualTo(2);
        ingredients.Should().OnlyContain(i => i.RecipeId.Value == _testRecipe.Id.Value);
    }

    [Fact]
    public async Task ShouldCreateEntity()
    {
        var request = new CreateIngredientDto(
            _testRecipe.Id.Value,
            "New Ingredient",
            "500g");

        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        response.IsSuccessStatusCode.Should().BeTrue();
        var ingredientDto = await response.ToResponseModel<IngredientDto>();
        ingredientDto.Name.Should().Be(request.Name);
        ingredientDto.Quantity.Should().Be(request.Quantity);

        var dbIngredient = await Context.Ingredients
            .FirstAsync(x => x.Id.Equals(new IngredientId(ingredientDto.Id.Value)));
        dbIngredient.Name.Should().Be(request.Name);
        dbIngredient.Quantity.Should().Be(request.Quantity);
    }

    [Fact]
    public async Task ShouldCreateEntityWithRelatedRecipe()
    {
        // Arrange - create related recipe
        var newCategory = CategoriesData.ThirdTestCategory();
        var newRecipe = RecipesData.ChocolateCakeRecipe(newCategory.Id);
        await Context.Categories.AddAsync(newCategory);
        await Context.Recipes.AddAsync(newRecipe);
        await SaveChangesAsync();

        var request = new CreateIngredientDto(
            newRecipe.Id.Value,
            "Chocolate",
            "200g");

        // Act - API call
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert - verify HTTP response
        response.IsSuccessStatusCode.Should().BeTrue();
        var ingredientDto = await response.ToResponseModel<IngredientDto>();

        // Assert - verify relationship in DB
        var dbIngredient = await Context.Ingredients
            .Include(i => i.Recipe)
            .FirstAsync(x => x.Id.Equals(new IngredientId(ingredientDto.Id.Value)));
        dbIngredient.RecipeId.Should().Be(newRecipe.Id);
        dbIngredient.Recipe.Should().NotBeNull();
        dbIngredient.Recipe!.Id.Should().Be(newRecipe.Id);
    }

    [Fact]
    public async Task ShouldNotCreateEntityWithInvalidData()
    {
        // Arrange - prepare request with empty name
        var request = new CreateIngredientDto(
            _testRecipe.Id.Value,
            "",
            "100g");

        // Act - API call
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert - verify validation error
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldUpdateEntity()
    {
        // Arrange
        var request = new UpdateIngredientDto(
            Id: _firstTestIngredient.Id.Value,
            RecipeId: _testRecipe.Id.Value,
            Name: "Updated Ingredient",
            Quantity: "300g");

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{_firstTestIngredient.Id.Value}", request);

        // Assert - verify response
        response.IsSuccessStatusCode.Should().BeTrue();
        var ingredientDto = await response.ToResponseModel<IngredientDto>();
        ingredientDto.Name.Should().Be(request.Name);
        ingredientDto.Quantity.Should().Be(request.Quantity);

        // Assert - verify DB
        var updatedIngredient = await Context.Ingredients
            .AsNoTracking()
            .FirstAsync(x => x.Id.Equals(_firstTestIngredient.Id));
        updatedIngredient.Name.Should().Be(request.Name);
        updatedIngredient.Quantity.Should().Be(request.Quantity);
    }

    [Fact]
    public async Task ShouldNotUpdateWithInvalidData()
    {
        // Arrange - prepare request with empty name
        var request = new UpdateIngredientDto(
            Id: _firstTestIngredient.Id.Value,
            RecipeId: _testRecipe.Id.Value,
            Name: "",
            Quantity: "100g");

        // Act - API call
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{_firstTestIngredient.Id.Value}", request);

        // Assert - verify validation error
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenUpdatingNonExistentEntity()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var request = new UpdateIngredientDto(
            nonExistentId,
            _testRecipe.Id.Value,
            "Name",
            "100g");

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{nonExistentId}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteEntity()
    {
        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{_firstTestIngredient.Id.Value}");

        // Assert - verify response
        response.IsSuccessStatusCode.Should().BeTrue();

        // Assert - verify deletion from DB
        var ingredientExists = await Context.Ingredients
            .AnyAsync(x => x.Id.Equals(_firstTestIngredient.Id));
        ingredientExists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldFilterIngredientsByRecipeId()
    {
        // Arrange - Create another recipe with different ingredients
        var anotherCategory = CategoriesData.ThirdTestCategory();
        var anotherRecipe = RecipesData.ChocolateCakeRecipe(anotherCategory.Id);
        var anotherIngredient = IngredientsData.FlourIngredient(anotherRecipe.Id);

        await Context.Categories.AddAsync(anotherCategory);
        await Context.Recipes.AddAsync(anotherRecipe);
        await Context.Ingredients.AddAsync(anotherIngredient);
        await SaveChangesAsync();

        // Act - get ingredients for the original recipe
        var response = await Client.GetAsync($"{BaseRoute}/recipe/{_testRecipe.Id.Value}");

        // Assert - verify only ingredients for the requested recipe are returned
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var ingredients = await response.ToResponseModel<List<IngredientDto>>();
        ingredients.Should().OnlyContain(i => i.RecipeId.Value == _testRecipe.Id.Value);
        ingredients.Should().NotContain(i => i.RecipeId.Value == anotherRecipe.Id.Value);
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenEntityDoesNotExist()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}