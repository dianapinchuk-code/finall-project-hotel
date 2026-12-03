using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Categories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Categories;
using Xunit;

namespace Api.Tests.Integration.Categories;
[Collection("IntegrationTests")]
public class CategoriesControllerTests(IntegrationTestWebFactory factory) : BaseIntegrationTest(factory)
{
    private readonly Category _existingCategory = CategoriesData.MainCategory();

    public override async Task InitializeAsync()
    {
        await Context.Categories.AddAsync(_existingCategory);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ShouldCreateCategory()
    {
        // Arrange
        var request = new CreateCategoryDto("Family Suite");

        // Act
        var response = await Client.PostAsJsonAsync("/categories", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await response.Content.ReadFromJsonAsync<CategoryDto>();
        created.Should().NotBeNull();
        created!.Name.Should().Be("Family Suite");

        var dbCategory = await Context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == new CategoryId(created.Id));

        dbCategory.Should().NotBeNull();
        dbCategory!.Name.Should().Be("Family Suite");
    }

    [Fact]
    public async Task ShouldReturnConflict_WhenCategoryNameAlreadyExists()
    {
        // Arrange
        var request = new CreateCategoryDto(_existingCategory.Name);

        // Act
        var response = await Client.PostAsJsonAsync("/categories", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldReturnBadRequest_WhenCreateCategoryInputIsInvalid()
    {
        // Arrange
        var request = new CreateCategoryDto(string.Empty);

        // Act
        var response = await Client.PostAsJsonAsync("/categories", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldGetCategoryById()
    {
        // Act
        var response = await Client.GetAsync($"/categories/{_existingCategory.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dto = await response.Content.ReadFromJsonAsync<CategoryDto>();
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_existingCategory.Id.Value);
        dto.Name.Should().Be(_existingCategory.Name);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenCategoryDoesNotExist()
    {
        // Act
        var response = await Client.GetAsync($"/categories/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}