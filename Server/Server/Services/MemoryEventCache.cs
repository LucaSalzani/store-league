using Microsoft.Extensions.Caching.Memory;
using Server.UnityLeagueApi;

namespace Server.Services;

public class MemoryEventCache : IEventCache
{
  private readonly IMemoryCache _cache;
  private const string CacheKey = "UnityLeagueEvents";
  private const string CacheMetaKey = "UnityLeagueEventsMeta";

  private record Meta(DateTimeOffset LastUpdated);

  public MemoryEventCache(IMemoryCache cache)
  {
    _cache = cache;
  }

  public EventList? GetCurrent()
  {
    return _cache.TryGetValue<EventList>(CacheKey, out var list) ? list : null;
  }

  public DateTimeOffset? LastUpdated
  {
    get
    {
      if (_cache.TryGetValue<Meta>(CacheMetaKey, out var meta))
      {
        return meta!.LastUpdated;
      }

      return null;
    }
  }

  public void Set(EventList list, DateTimeOffset fetchedAt)
  {
    // We don't set expiration because a background service refreshes periodically; keeping it in memory.
    _cache.Set(CacheKey, list);
    _cache.Set(CacheMetaKey, new Meta(fetchedAt));
  }
}