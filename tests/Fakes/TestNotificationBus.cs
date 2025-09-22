using DatumBlog.Application.Services;

namespace DatumBlog.Tests.Fakes;

public class TestNotificationBus : INotificationBus
{
    public List<string> Sent { get; } = new();

    public Task BroadcastAsync(object payload, CancellationToken ct = default)
    {
        // serializa para facilitar asserções
        var json = System.Text.Json.JsonSerializer.Serialize(payload);
        Sent.Add(json);
        return Task.CompletedTask;
    }
}
