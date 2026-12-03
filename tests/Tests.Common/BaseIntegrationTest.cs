using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Tests.Common;

public abstract class BaseIntegrationTest : IAsyncLifetime
{
    private readonly IServiceScope _scope;
    protected readonly IntegrationTestWebFactory Factory;
    protected readonly HttpClient Client;
    protected readonly ApplicationDbContext Context;

    protected BaseIntegrationTest(IntegrationTestWebFactory factory)
    {
        Factory = factory;
        Client = factory.CreateClient();
        _scope = factory.Services.CreateScope();
        Context = _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    }

    public virtual Task InitializeAsync() => Task.CompletedTask;

    public virtual async Task DisposeAsync()
    {
        await Context.RoomImages.ExecuteDeleteAsync();
        await Context.RoomCategories.ExecuteDeleteAsync();
        await Context.Rooms.ExecuteDeleteAsync();
        await Context.Categories.ExecuteDeleteAsync();
        Factory.NotificationService.Clear();
        _scope.Dispose();
    }
}