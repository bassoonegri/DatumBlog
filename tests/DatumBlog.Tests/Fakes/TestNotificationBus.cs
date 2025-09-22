using DatumBlog.Application.Services;

namespace DatumBlog.Tests.Fakes;

public class TestNotificationBus : INotificationBus
{
    public List<string> Sent { get; } = new();

    public Task BroadcastAsync(object payload, CancellationToken ct = default)
    {
        Sent.Add(System.Text.Json.JsonSerializer.Serialize(payload));
        return Task.CompletedTask;
    }
}
