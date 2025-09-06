using Server.UnityLeagueApi;

namespace Server.Services;

public interface IEventQueryService
{
  IEnumerable<Event> Query(
    DateTime? fromDate = null,
    DateTime? toDate = null,
    string? format = null,
    string? category = null,
    bool? finished = null,
    string? search = null);
}