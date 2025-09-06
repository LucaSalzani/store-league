using Server.UnityLeagueApi;

namespace Server.Services;

public interface IEventCache
{
  EventList? GetCurrent();
  DateTimeOffset? LastUpdated { get; }
  void Set(EventList list, DateTimeOffset fetchedAt);
}