using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Server.UnityLeagueApi;

namespace Server.Services;

public class EventFetchService : BackgroundService
{
  private readonly IHttpClientFactory _httpClientFactory;
  private readonly ILogger<EventFetchService> _logger;
  private readonly IEventCache _cache;

  private const string InitialUrl = "http://unityleague.ch/api/events/?organizer=100&format=json";
  private static readonly TimeSpan RefreshInterval = TimeSpan.FromMinutes(30);

  public EventFetchService(IHttpClientFactory httpClientFactory, ILogger<EventFetchService> logger, IEventCache cache)
  {
    _httpClientFactory = httpClientFactory;
    _logger = logger;
    _cache = cache;
  }

  protected override async Task ExecuteAsync(CancellationToken stoppingToken)
  {
    // Initial fetch quickly on startup
    await SafeFetchAndCache(stoppingToken);

    while (!stoppingToken.IsCancellationRequested)
    {
      try
      {
        await Task.Delay(RefreshInterval, stoppingToken);
      }
      catch (TaskCanceledException)
      {
        break;
      }

      await SafeFetchAndCache(stoppingToken);
    }
  }

  private async Task SafeFetchAndCache(CancellationToken ct)
  {
    try
    {
      var now = DateTimeOffset.Now;
      var client = _httpClientFactory.CreateClient("UnityLeague");
      var allEvents = new List<Event>();
      string? url = InitialUrl;
      var options = new JsonSerializerOptions
      {
        PropertyNameCaseInsensitive = true
      };

      while (!string.IsNullOrWhiteSpace(url) && !ct.IsCancellationRequested)
      {
        using var resp = await client.GetAsync(url, ct);
        if (!resp.IsSuccessStatusCode)
        {
          _logger.LogWarning("UnityLeague API returned non-success status {StatusCode} for {Url}", resp.StatusCode,
            url);
          break;
        }

        await using var stream = await resp.Content.ReadAsStreamAsync(ct);
        var page = await JsonSerializer.DeserializeAsync<EventList>(stream, options, ct);
        if (page == null)
        {
          _logger.LogWarning("Failed to deserialize UnityLeague API response at {Url}", url);
          break;
        }

        if (page.Results != null && page.Results.Count > 0)
        {
          allEvents.AddRange(page.Results);
        }

        url = string.IsNullOrWhiteSpace(page.Next) ? null : page.Next;
      }

      var list = new EventList
      {
        Next = string.Empty,
        Previous = string.Empty,
        Results = allEvents
      };

      _cache.Set(list, now);
      _logger.LogInformation("Fetched and cached {Count} UnityLeague events at {Time}", allEvents.Count, now);
    }
    catch (OperationCanceledException)
    {
      // shutdown
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error while fetching UnityLeague events");
    }
  }
}