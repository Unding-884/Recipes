using System.Net;
using System.Net.Http.Json;
using Api.Dtos.RecipeComments;
using Application.Commands.RecipeComments;
using Domain.Entities;
using Domain.Ids;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Xunit;

namespace tests.Api.Tests.Integration;

public class RecipeCommentsControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private const string BaseRoute = "/recipe-comments";
    
    private Category _testCategory = null!;
    private Recipe _testRecipe = null!;
    private RecipeComment _firstTestComment = null!;
    private RecipeComment _secondTestComment = null!;

    public RecipeCommentsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
    }

    public async Task InitializeAsync()
    {
        _testCategory = Category.New(CategoryId.New(), "Test Category", "Test Description");
        await Context.Categories.AddAsync(_testCategory);

        var recipeId = RecipeId.New();
        var categoryRecipe = CategoryRecipe.New(_testCategory.Id, recipeId);
        
        _testRecipe = Recipe.New(
            recipeId, 
            "Test Recipe", 
            "Test Description",
            DifficultyLevel.Easy, 
            30,
            new[] { categoryRecipe });
        
        await Context.Recipes.AddAsync(_testRecipe);
        
        _firstTestComment = RecipeComment.New(
            RecipeCommentId.New(), 
            _testRecipe.Id, 
            "First Comment", 
            "First comment content");
        
        _secondTestComment = RecipeComment.New(
            RecipeCommentId.New(), 
            _testRecipe.Id, 
            "Second Comment", 
            "Second comment content");

        await Context.RecipeComments.AddRangeAsync(_firstTestComment, _secondTestComment);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        Context.RecipeComments.RemoveRange(Context.RecipeComments);
        Context.Recipes.RemoveRange(Context.Recipes);
        Context.CategoryRecipes.RemoveRange(Context.CategoryRecipes);
        Context.Categories.RemoveRange(Context.Categories);
        await SaveChangesAsync();
    }

    [Fact]
    public async Task ShouldGetAllRecipeComments()
    {
        // Arrange

        // Act
        var response = await Client.GetAsync(BaseRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var recipeComments = await response.ToResponseModel<List<RecipeCommentDto>>();
        recipeComments.Should().NotBeEmpty();
        recipeComments.Should().HaveCountGreaterThanOrEqualTo(2);
    }

    [Fact]
    public async Task ShouldGetRecipeCommentById()
    {
        // Arrange

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/{_firstTestComment.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var recipeComment = await response.ToResponseModel<RecipeCommentDto>();
        recipeComment.Id.Should().Be(_firstTestComment.Id.Value);
        recipeComment.Title.Should().Be(_firstTestComment.Title);
    }

    [Fact]
    public async Task ShouldGetRecipeCommentsByRecipeId()
    {
        // Arrange

        // Act
        var response = await Client.GetAsync($"{BaseRoute}/recipe/{_testRecipe.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var recipeComments = await response.ToResponseModel<List<RecipeCommentDto>>();
        recipeComments.Should().HaveCount(2);
        recipeComments.All(c => c.RecipeId == _testRecipe.Id.Value).Should().BeTrue();
    }

    [Fact]
    public async Task ShouldCreateEntity()
    {
        // Arrange
        var request = new CreateRecipeCommentDto(
            _testRecipe.Id.Value,
            "New Comment",
            "This is a new comment content");

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var recipeCommentDto = await response.ToResponseModel<RecipeCommentDto>();
        recipeCommentDto.Title.Should().Be(request.Title);
        recipeCommentDto.Content.Should().Be(request.Content);
        recipeCommentDto.RecipeId.Should().Be(request.RecipeId);

        var dbRecipeComment = await Context.RecipeComments
            .FirstAsync(x => x.Id.Equals(new RecipeCommentId(recipeCommentDto.Id!.Value)));
        dbRecipeComment.Title.Should().Be(request.Title);
        dbRecipeComment.Content.Should().Be(request.Content);
    }

    [Fact]
    public async Task ShouldNotCreateEntityWithInvalidData()
    {
        // Arrange
        var request = new CreateRecipeCommentDto(
            _testRecipe.Id.Value,
            "",
            "Content");

        // Act
        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldUpdateEntity()
    {
        // Arrange
        var request = new UpdateRecipeCommentDto(
            _firstTestComment.Id.Value,
            _testRecipe.Id.Value,
            "Updated Title",
            "Updated content for the comment");

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{_firstTestComment.Id.Value}", request);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();
        var recipeCommentDto = await response.ToResponseModel<RecipeCommentDto>();
        recipeCommentDto.Title.Should().Be(request.Title);
        recipeCommentDto.Content.Should().Be(request.Content);

        var updatedRecipeComment = await Context.RecipeComments
            .AsNoTracking()
            .FirstAsync(x => x.Id.Equals(_firstTestComment.Id));
        updatedRecipeComment.Title.Should().Be(request.Title);
        updatedRecipeComment.Content.Should().Be(request.Content);
        updatedRecipeComment.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task ShouldNotUpdateWithInvalidData()
    {
        // Arrange
        var request = new UpdateRecipeCommentDto(
            _firstTestComment.Id.Value,
            _testRecipe.Id.Value,
            "",
            "Content");

        // Act
        var response = await Client.PutAsJsonAsync($"{BaseRoute}/{_firstTestComment.Id.Value}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldDeleteEntity()
    {
        // Arrange

        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{_firstTestComment.Id.Value}");

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var recipeCommentExists = await Context.RecipeComments
            .AnyAsync(x => x.Id.Equals(_firstTestComment.Id));
        recipeCommentExists.Should().BeFalse();
    }
}