using System.Collections.Concurrent;
using System.Text;


namespace DatumBlog.Realtime;


public class WebSocketHub
{
    private readonly ConcurrentDictionary<string, System.Net.WebSockets.WebSocket> _sockets = new();


    public void Add(string id, System.Net.WebSockets.WebSocket socket) => _sockets[id] = socket;
    public void Remove(string id) => _sockets.TryRemove(id, out _);


    public async Task BroadcastAsync(object payload, CancellationToken ct = default)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(payload);
        var bytes = Encoding.UTF8.GetBytes(json);
        var seg = new ArraySegment<byte>(bytes);


        var toRemove = new List<string>();
        foreach (var (id, ws) in _sockets)
        {
            try
            {
                if (ws.State == System.Net.WebSockets.WebSocketState.Open)
                    await ws.SendAsync(seg, System.Net.WebSockets.WebSocketMessageType.Text, true, ct);
                else
                    toRemove.Add(id);
            }
            catch { toRemove.Add(id); }
        }
        foreach (var id in toRemove) _sockets.TryRemove(id, out _);
    }
}