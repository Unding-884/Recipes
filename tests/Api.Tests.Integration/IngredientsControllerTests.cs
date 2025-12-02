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
    
    private readonly Category TestCategory;
    private readonly Recipe TestRecipe;
    private readonly Ingredient FirstTestIngredient;
    private readonly Ingredient SecondTestIngredient;

    public IngredientsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        TestCategory = CategoriesData.FirstTestCategory();
        TestRecipe = RecipesData.FirstTestRecipe(TestCategory.Id);
        FirstTestIngredient = IngredientsData.FirstTestIngredient(TestRecipe.Id);
        SecondTestIngredient = IngredientsData.SecondTestIngredient(TestRecipe.Id);
    }

    public async Task InitializeAsync()
    {
        await Context.Categories.AddAsync(TestCategory);
        await Context.Recipes.AddAsync(TestRecipe);
        await Context.Ingredients.AddRangeAsync(FirstTestIngredient, SecondTestIngredient);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        Context.Ingredients.RemoveRange(Context.Ingredients);
        Context.Recipes.RemoveRange(Context.Recipes);
        Context.CategoryRecipes.RemoveRange(Context.CategoryRecipes);
        Context.Categories.RemoveRange(Context.Categories);
        await SaveChangesAsync();
    }

    [Fact]
    public async Task ShouldGetAllIngredients()
    {
        // Act
        var response = await Client.GetAsync(BaseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var ingredients = await response.ToResponseModel<List<IngredientDto>>();
        ingredients.Should().NotBeEmpty();
        ingredients.Should().HaveCountGreaterThanOrEqualTo(2);
    }

    [Fact]
    public async Task ShouldGetEntityById()
    {
        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{FirstTestIngredient.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var ingredientDto = await response.ToResponseModel<IngredientDto>();
        ingredientDto.Id.Should().Be(FirstTestIngredient.Id);
        ingredientDto.Name.Should().Be(FirstTestIngredient.Name);
        ingredientDto.Quantity.Should().Be(FirstTestIngredient.Quantity);
    }

    [Fact]
    public async Task ShouldGetIngredientsByRecipe()
    {
        // Arrange

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/recipe/{TestRecipe.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var ingredients = await response.ToResponseModel<List<IngredientDto>>();
        ingredients.Should().NotBeEmpty();
        ingredients.Should().HaveCountGreaterThanOrEqualTo(2);
        ingredients.Should().OnlyContain(i => i.RecipeId.Value == TestRecipe.Id.Value);
    }

    [Fact]
    public async Task ShouldCreateEntity()
    {
        // Arrange
        var request = new CreateIngredientDto(
            TestRecipe.Id.Value,
            "New Ingredient",
            "500g");

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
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
        // Arrange
        var newCategory = CategoriesData.ThirdTestCategory();
        var newRecipe = RecipesData.SecondTestRecipe(newCategory.Id);
        await Context.Categories.AddAsync(newCategory);
        await Context.Recipes.AddAsync(newRecipe);
        await SaveChangesAsync();

        var request = new CreateIngredientDto(
            newRecipe.Id.Value,
            "Chocolate",
            "200g");

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var ingredientDto = await response.ToResponseModel<IngredientDto>();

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
        // Arrange
        var request = new CreateIngredientDto(
            TestRecipe.Id.Value,
            "",
            "100g");

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldUpdateEntity()
    {
        // Arrange
        var request = new UpdateIngredientDto(
            Id: FirstTestIngredient.Id.Value,
            RecipeId: TestRecipe.Id.Value,
            Name: "Updated Ingredient",
            Quantity: "300g");

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{FirstTestIngredient.Id.Value}", request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var ingredientDto = await response.ToResponseModel<IngredientDto>();
        ingredientDto.Name.Should().Be(request.Name);
        ingredientDto.Quantity.Should().Be(request.Quantity);

        var updatedIngredient = await Context.Ingredients
            .AsNoTracking()
            .FirstAsync(x => x.Id.Equals(FirstTestIngredient.Id));
        updatedIngredient.Name.Should().Be(request.Name);
        updatedIngredient.Quantity.Should().Be(request.Quantity);
    }

    [Fact]
    public async Task ShouldNotUpdateWithInvalidData()
    {
        // Arrange
        var request = new UpdateIngredientDto(
            Id: FirstTestIngredient.Id.Value,
            RecipeId: TestRecipe.Id.Value,
            Name: "",
            Quantity: "100g");

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{FirstTestIngredient.Id.Value}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldReturnNotFoundWhenUpdatingNonExistentEntity()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var request = new UpdateIngredientDto(
            nonExistentId,
            TestRecipe.Id.Value,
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
        var response = await Client.DeleteAsync($"{BaseRoute}/{FirstTestIngredient.Id.Value}");

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var ingredientExists = await Context.Ingredients
            .AnyAsync(x => x.Id.Equals(FirstTestIngredient.Id));
        ingredientExists.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldFilterIngredientsByRecipeId()
    {
        // Arrange
        var anotherCategory = CategoriesData.ThirdTestCategory();
        var anotherRecipe = RecipesData.ThirdTestRecipe(anotherCategory.Id);
        var anotherIngredient = IngredientsData.FlourIngredient(anotherRecipe.Id);

        await Context.Categories.AddAsync(anotherCategory);
        await Context.Recipes.AddAsync(anotherRecipe);
        await Context.Ingredients.AddAsync(anotherIngredient);
        await SaveChangesAsync();

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/recipe/{TestRecipe.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var ingredients = await response.ToResponseModel<List<IngredientDto>>();
        ingredients.Should().OnlyContain(i => i.RecipeId.Value == TestRecipe.Id.Value);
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

    [Fact]
    public async Task ShouldMaintainRecipeRelationshipAfterUpdate()
    {
        // Arrange
        var request = new UpdateIngredientDto(
            Id: FirstTestIngredient.Id.Value,
            RecipeId: TestRecipe.Id.Value,
            Name: "Updated but same recipe",
            Quantity: "150g");

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{FirstTestIngredient.Id.Value}", request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var ingredientsForRecipe = await Context.Ingredients
            .AsNoTracking()
            .Where(i => i.RecipeId == TestRecipe.Id)
            .ToListAsync();
        ingredientsForRecipe.Should().Contain(i => i.Id == FirstTestIngredient.Id);
    }
}