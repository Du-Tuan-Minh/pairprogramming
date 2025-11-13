using Microsoft.Extensions.Caching.Memory;

namespace RealTimeCollaborativeApp.Services.Realtime;

public class SessionRealtimeState
{
    private readonly IMemoryCache _cache;
    public SessionRealtimeState(IMemoryCache cache) => _cache = cache;

    public Guid? GetEditor(Guid sessionId) =>
        _cache.Get<Guid?>($"editor:{sessionId}");

    public bool TryRequestControl(Guid sessionId, Guid userId)
    {
        var key = $"editor:{sessionId}";
        var current = _cache.Get<Guid?>(key);
        if (current == null)
        {
            _cache.Set(key, userId);
            return true;
        }
        return current == userId;
    }

    public bool ReleaseControl(Guid sessionId, Guid userId)
    {
        var key = $"editor:{sessionId}";
        if (_cache.TryGetValue(key, out Guid? current) && current == userId)
        {
            _cache.Remove(key);
            return true;
        }
        return false;
    }

    public int GetVersion(Guid sessionId) =>
        _cache.GetOrCreate($"version:{sessionId}", _ => 0);

    public int IncrementVersion(Guid sessionId)
    {
        var key = $"version:{sessionId}";
        var current = _cache.GetOrCreate(key, _ => 0) + 1;
        _cache.Set(key, current);
        return current;
    }

    public void ResetVersion(Guid sessionId)
    {
        _cache.Remove($"version:{sessionId}");
        _cache.Remove($"editor:{sessionId}");
    }

}
