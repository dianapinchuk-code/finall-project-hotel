using System.Collections.Concurrent;
using Application.Common.Interfaces.Services;
using Domain.Rooms;

namespace Tests.Common.TestDoubles;

public class InMemoryNotificationService : INotificationService
{
    private readonly ConcurrentBag<Room> _sentNotifications = [];

    public IReadOnlyCollection<Room> SentNotifications => _sentNotifications;

    public Task SendRoomCreatedNotificationAsync(Room room, CancellationToken cancellationToken)
    {
        _sentNotifications.Add(room);
        return Task.CompletedTask;
    }

    public void Clear() => _sentNotifications.Clear();
}