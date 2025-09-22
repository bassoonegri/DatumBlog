using DatumBlog.Application.Services;

namespace DatumBlog.Realtime;

public class WebSocketNotificationBus : INotificationBus
{
    private readonly WebSocketHub _hub;
    public WebSocketNotificationBus(WebSocketHub hub) => _hub = hub;

    public Task BroadcastAsync(object payload, CancellationToken ct = default)
        => _hub.BroadcastAsync(payload, ct);
}
