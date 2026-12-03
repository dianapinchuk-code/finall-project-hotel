using Domain.Categories;
using Domain.Rooms;

namespace Tests.Data.Rooms;

public static class RoomsData
{
    public static Room MainRoom(
        CategoryId categoryId,
        string? title = null,
        RoomAttributes? attributes = null)
    {
        var room = Room.New(
            RoomId.New(),
            title ?? "Presidential Suite",
            "Spacious luxury room with panoramic view",
            attributes ?? new RoomAttributes(5, 2, "Sea"));

        room.AddCategory(new RoomCategory(room.Id, categoryId));
        return room;
    }

    public static RoomImage MainRoomImage(RoomId roomId, string originalName = "photo.jpg")
        => RoomImage.New(RoomImageId.New(), originalName, roomId);
}