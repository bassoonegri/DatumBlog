namespace DatumBlog.Application.Services;

public interface INotificationBus
{
    Task BroadcastAsync(object payload, CancellationToken ct = default);
}
