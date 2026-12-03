using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Categories;
using Domain.Rooms;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Categories;
using Tests.Data.Rooms;
using Xunit;

namespace Api.Tests.Integration.Rooms;
[Collection("IntegrationTests")]
public class RoomImagesControllerTests(IntegrationTestWebFactory factory) : BaseIntegrationTest(factory)
{
    private readonly Category _category = CategoriesData.MainCategory();
    private Room _room = null!;

    public override async Task InitializeAsync()
    {
        await Context.Categories.AddAsync(_category);
        _room = RoomsData.MainRoom(_category.Id);
        await Context.Rooms.AddAsync(_room);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ShouldUploadImageToExistingRoom()
    {
        // Arrange
        using var content = new MultipartFormDataContent();
        var fileBytes = new ByteArrayContent([1, 2, 3, 4]);
        fileBytes.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        content.Add(fileBytes, "file", "suite-view.jpg");

        // Act
        var response = await Client.PostAsync($"/rooms/{_room.Id.Value}/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var uploaded = await response.Content.ReadFromJsonAsync<RoomImageDto>();
        uploaded.Should().NotBeNull();
        uploaded!.OriginalName.Should().Be("suite-view.jpg");
        uploaded.RoomId.Should().Be(_room.Id.Value);

        var dbImage = await Context.RoomImages
            .AsNoTracking()
            .FirstOrDefaultAsync(ri => ri.Id == new RoomImageId(uploaded.Id));

        dbImage.Should().NotBeNull();

        var expectedPath = $"{_room.Id.Value}/{uploaded.Id}.jpg";
        Factory.FileStorage.StoredFiles.Should().ContainKey(expectedPath);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenUploadImageToUnknownRoom()
    {
        // Arrange
        using var content = new MultipartFormDataContent();
        var fileBytes = new ByteArrayContent([1, 2, 3, 4]);
        fileBytes.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        content.Add(fileBytes, "file", "test.png");

        // Act
        var response = await Client.PostAsync($"/rooms/{Guid.NewGuid()}/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}