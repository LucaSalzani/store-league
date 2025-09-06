using Server.UnityLeagueApi;

namespace Server.Services;

public class EventQueryService : IEventQueryService
{
  private readonly IEventCache _cache;

  public EventQueryService(IEventCache cache)
  {
    _cache = cache;
  }

  public IEnumerable<Event> Query(
    DateTime? fromDate = null,
    DateTime? toDate = null,
    string? format = null,
    string? category = null,
    bool? finished = null,
    string? search = null)
  {
    var list = _cache.GetCurrent();
    var items = list?.Results ?? new List<Event>();

    IEnumerable<Event> q = items;

    if (fromDate.HasValue)
    {
      var from = fromDate.Value.Date;
      q = q.Where(e => e.EventDate.Date >= from);
    }

    if (toDate.HasValue)
    {
      var to = toDate.Value.Date;
      q = q.Where(e => e.EventDate.Date <= to);
    }

    if (!string.IsNullOrWhiteSpace(format))
    {
      var formats = format.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Select(s => s.ToLowerInvariant())
        .ToHashSet();
      q = q.Where(e => formats.Contains((e.Format ?? string.Empty).ToLowerInvariant()));
    }

    if (!string.IsNullOrWhiteSpace(category))
    {
      var categories = category.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Select(s => s.ToLowerInvariant())
        .ToHashSet();
      q = q.Where(e => categories.Contains((e.Category ?? string.Empty).ToLowerInvariant()));
    }

    if (finished.HasValue)
    {
      var now = DateTime.Now;
      q = q.Where(e => IsFinished(e, now) == finished.Value);
    }

    if (!string.IsNullOrWhiteSpace(search))
    {
      var s = search.Trim().ToLowerInvariant();
      q = q.Where(e => (e.Name ?? string.Empty).ToLowerInvariant().Contains(s)
                       || (e.Description ?? string.Empty).ToLowerInvariant().Contains(s));
    }

    return q.OrderBy(e => e.EventDate).ThenBy(e => e.StartTimeSpan);
  }

  private static bool IsFinished(Event e, DateTime now)
  {
    var eventDate = e.EventDate;
    if (eventDate == DateTime.MinValue)
    {
      // If date can't be parsed, consider not finished to avoid hiding data.
      return false;
    }

    var dateOnlyNow = now.Date;
    if (eventDate.Date < dateOnlyNow) return true;
    if (eventDate.Date > dateOnlyNow) return false;

    // Same day: compare end time if available
    var end = e.EndTimeSpan;
    if (end == TimeSpan.Zero) return false;
    return now.TimeOfDay >= end;
  }
}