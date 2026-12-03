using System.Net;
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
public class RoomsControllerTests(IntegrationTestWebFactory factory) : BaseIntegrationTest(factory)
{
    private readonly Category _mainCategory = CategoriesData.MainCategory();
    private readonly Category _secondCategory = CategoriesData.SecondCategory();
    private Room _existingRoom = null!;

    public override async Task InitializeAsync()
    {
        await Context.Categories.AddRangeAsync(_mainCategory, _secondCategory);

        _existingRoom = RoomsData.MainRoom(_mainCategory.Id);
        await Context.Rooms.AddAsync(_existingRoom);

        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    [Fact]
    public async Task ShouldListRoomsWithCategories()
    {
        // Act
        var response = await Client.GetAsync("/rooms");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var rooms = await response.Content.ReadFromJsonAsync<List<RoomDto>>();
        rooms.Should().NotBeNull();
        rooms!.Should().ContainSingle(r => r.Id == _existingRoom.Id.Value);

        var room = rooms.First(r => r.Id == _existingRoom.Id.Value);
        room.Categories.Should().ContainSingle(c => c.Id == _mainCategory.Id.Value);
    }

    [Fact]
    public async Task ShouldCreateRoom_WithCategoriesAttributesAndNotification()
    {
        // Arrange
        var request = new CreateRoomDto(
            "Oceanfront Deluxe",
            "Bright room right next to the beach",
            [_mainCategory.Id.Value, _secondCategory.Id.Value],
            new RoomAttributesDto(3, 4, "Ocean"));

        // Act
        var response = await Client.PostAsJsonAsync("/rooms", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await response.Content.ReadFromJsonAsync<RoomDto>();
        created.Should().NotBeNull();

        var dbRoom = await Context.Rooms
            .AsNoTracking()
            .Include(r => r.Categories)
            .FirstOrDefaultAsync(r => r.Id == new RoomId(created!.Id));

        dbRoom.Should().NotBeNull();
        dbRoom!.Title.Should().Be("Oceanfront Deluxe");
        dbRoom.Attributes.Floor.Should().Be(3);
        dbRoom.Attributes.Capacity.Should().Be(4);
        dbRoom.Attributes.ViewType.Should().Be("Ocean");
        dbRoom.Categories.Should().HaveCount(2);

        Factory.NotificationService.SentNotifications
            .Should().Contain(r => r.Id == dbRoom.Id);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenCreateRoomWithUnknownCategoryId()
    {
        // Arrange
        var missingCategoryId = Guid.NewGuid();
        var request = new CreateRoomDto(
            "Garden Room",
            "Quiet room facing the garden",
            [_mainCategory.Id.Value, missingCategoryId]);

        // Act
        var response = await Client.PostAsJsonAsync("/rooms", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain(missingCategoryId.ToString());
    }

    [Fact]
    public async Task ShouldReturnConflict_WhenCreateRoomWithExistingTitle()
    {
        // Arrange
        var request = new CreateRoomDto(
            _existingRoom.Title,
            "Another valid description here",
            [_mainCategory.Id.Value]);

        // Act
        var response = await Client.PostAsJsonAsync("/rooms", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldReturnBadRequest_WhenCreateRoomInputIsInvalid()
    {
        // Arrange
        var request = new CreateRoomDto(
            "ab",
            "x",
            []);

        // Act
        var response = await Client.PostAsJsonAsync("/rooms", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ShouldUpdateRoom_AndResyncCategories()
    {
        // Arrange
        var request = new UpdateRoomDto(
            _existingRoom.Id.Value,
            "Updated Presidential Suite",
            "Updated description with new amenities",
            [_secondCategory.Id.Value],
            new RoomAttributesDto(10, 5, "City"));

        // Act
        var response = await Client.PutAsJsonAsync("/rooms", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dbRoom = await Context.Rooms
            .AsNoTracking()
            .Include(r => r.Categories)
            .FirstOrDefaultAsync(r => r.Id == _existingRoom.Id);

        dbRoom.Should().NotBeNull();
        dbRoom!.Title.Should().Be("Updated Presidential Suite");
        dbRoom.Description.Should().Be("Updated description with new amenities");
        dbRoom.Attributes.Floor.Should().Be(10);
        dbRoom.Attributes.Capacity.Should().Be(5);
        dbRoom.Attributes.ViewType.Should().Be("City");

        dbRoom.Categories.Should().ContainSingle(c => c.CategoryId == _secondCategory.Id);
        dbRoom.Categories.Should().NotContain(c => c.CategoryId == _mainCategory.Id);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenUpdateRoomWithUnknownCategoryId()
    {
        // Arrange
        var missingCategoryId = Guid.NewGuid();
        var request = new UpdateRoomDto(
            _existingRoom.Id.Value,
            "Updated Title",
            "Valid updated description",
            [missingCategoryId]);

        // Act
        var response = await Client.PutAsJsonAsync("/rooms", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenUpdateUnknownRoom()
    {
        // Arrange
        var request = new UpdateRoomDto(
            Guid.NewGuid(),
            "Nonexistent Room",
            "Valid updated description",
            [_mainCategory.Id.Value]);

        // Act
        var response = await Client.PutAsJsonAsync("/rooms", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteRoom_AndCascadeLinksAndAttachments()
    {
        // Arrange
        var image = RoomsData.MainRoomImage(_existingRoom.Id);
        await Context.RoomImages.AddAsync(image);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.DeleteAsync($"/rooms/{_existingRoom.Id.Value}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var roomExists = await Context.Rooms.AsNoTracking().AnyAsync(r => r.Id == _existingRoom.Id);
        var linksExist = await Context.RoomCategories.AsNoTracking().AnyAsync(rc => rc.RoomId == _existingRoom.Id);
        var imagesExist = await Context.RoomImages.AsNoTracking().AnyAsync(ri => ri.RoomId == _existingRoom.Id);

        roomExists.Should().BeFalse();
        linksExist.Should().BeFalse();
        imagesExist.Should().BeFalse();
    }

    [Fact]
    public async Task ShouldReturnNotFound_WhenDeleteUnknownRoom()
    {
        // Act
        var response = await Client.DeleteAsync($"/rooms/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}