using System.Net;
using System.Net.Http.Json;
using Api.Dtos.Categories;
using Domain.Entities;
using Domain.Ids;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using tests.Tests.Data;
using Xunit;

namespace tests.Api.Tests.Integration;

public class CategoriesControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private const string BaseRoute = "/categories";
    
    private readonly Category _firstTestCategory;
    private readonly Category _secondTestCategory;

    public CategoriesControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestCategory = CategoriesData.FirstTestCategory();
        _secondTestCategory = CategoriesData.SecondTestCategory();
    }

    public async Task InitializeAsync()
    {
        await Context.Categories.AddRangeAsync(_firstTestCategory, _secondTestCategory);
        await SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        Context.Categories.RemoveRange(Context.Categories);
        await SaveChangesAsync();
    }

    [Fact]
    public async Task ShouldGetAllCategories()
    {
        var response = await Client.GetAsync(BaseRoute);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var categories = await response.ToResponseModel<List<CategoryDto>>();
        categories.Should().NotBeEmpty();
        categories.Should().HaveCountGreaterThanOrEqualTo(2);
    }

    [Fact]
    public async Task ShouldCreateEntity()
    {
        var request = new CreateCategoryDto("New Category", "New Description");

        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        response.IsSuccessStatusCode.Should().BeTrue();
        var categoryDto = await response.ToResponseModel<CategoryDto>();
        categoryDto.Name.Should().Be(request.Name);
        categoryDto.Description.Should().Be(request.Description);

        var dbCategory = await Context.Categories
            .FirstAsync(x => x.Id.Equals(new CategoryId(categoryDto.Id.Value)));
        dbCategory.Name.Should().Be(request.Name);
        dbCategory.Description.Should().Be(request.Description);
    }

    [Fact]
    public async Task ShouldNotCreateEntityWithInvalidData()
    {
        var request = new CreateCategoryDto("", "Description");

        var response = await Client.PostAsJsonAsync(BaseRoute, request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldUpdateEntity()
    {
        var request = new UpdateCategoryDto(
            Id: _firstTestCategory.Id.Value,
            Name: "Updated Name",
            Description: "Updated Description");

        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        response.IsSuccessStatusCode.Should().BeTrue();
        var categoryDto = await response.ToResponseModel<CategoryDto>();
        categoryDto.Name.Should().Be(request.Name);
        categoryDto.Description.Should().Be(request.Description);

        var updatedCategory = await Context.Categories
            .AsNoTracking()
            .FirstAsync(x => x.Id.Equals(_firstTestCategory.Id));
        updatedCategory.Name.Should().Be(request.Name);
        updatedCategory.Description.Should().Be(request.Description);
    }

    [Fact]
    public async Task ShouldNotUpdateWithInvalidData()
    {
        var request = new UpdateCategoryDto(
            Id: _firstTestCategory.Id.Value,
            Name: "",
            Description: "Description");

        var response = await Client.PutAsJsonAsync(BaseRoute, request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldDeleteEntity()
    {
        // Act
        var response = await Client.DeleteAsync($"{BaseRoute}/{_firstTestCategory.Id.Value}");

        response.IsSuccessStatusCode.Should().BeTrue();

        var categoryExists = await Context.Categories
            .AnyAsync(x => x.Id.Equals(_firstTestCategory.Id));
        categoryExists.Should().BeFalse();
    }
}