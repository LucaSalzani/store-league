using System.Text.Json.Serialization;

namespace Server.UnityLeagueApi;

public class EventList
{
  [JsonPropertyName("next")]
  public string Next { get; set; } = string.Empty;

  [JsonPropertyName("previous")]
  public string Previous { get; set; } = string.Empty;

  [JsonPropertyName("results")]
  public List<Event> Results { get; set; } = [];
}

public class Event
{
  [JsonPropertyName("api_url")]
  public string ApiUrl { get; set; } = string.Empty;

  [JsonPropertyName("name")]
  public string Name { get; set; } = string.Empty;

  [JsonPropertyName("date")]
  public string Date { get; set; } = string.Empty;

  [JsonPropertyName("start_time")]
  public string StartTime { get; set; } = string.Empty;

  [JsonPropertyName("end_time")]
  public string EndTime { get; set; } = string.Empty;

  [JsonPropertyName("format")]
  public string Format { get; set; } = string.Empty;

  [JsonPropertyName("category")]
  public string Category { get; set; } = string.Empty;

  [JsonPropertyName("url")]
  public string Url { get; set; } = string.Empty;

  [JsonPropertyName("description")]
  public string Description { get; set; } = string.Empty;

  [JsonPropertyName("organizer")]
  public string Organizer { get; set; } = string.Empty;

  [JsonPropertyName("results")]
  public List<PlayerResult> Results { get; set; } = [];
  
  public DateTime EventDate => DateTime.TryParse(Date, out var date) ? date : DateTime.MinValue;
        
  public TimeSpan StartTimeSpan => TimeSpan.TryParse(StartTime, out var time) ? time : TimeSpan.Zero;
        
  public TimeSpan EndTimeSpan => TimeSpan.TryParse(EndTime, out var time) ? time : TimeSpan.Zero;

}

public class PlayerResult
{
  [JsonPropertyName("player")]
  public string Player { get; set; } = string.Empty;

  [JsonPropertyName("single_elimination_result")]
  public int? SingleEliminationResult { get; set; }

  [JsonPropertyName("ranking")]
  public int Ranking { get; set; }

  [JsonPropertyName("win_count")]
  public int WinCount { get; set; }

  [JsonPropertyName("loss_count")]
  public int LossCount { get; set; }

  [JsonPropertyName("draw_count")]
  public int DrawCount { get; set; }

  // Convenience properties
  public int TotalGames => WinCount + LossCount + DrawCount;
        
  public double WinRate => TotalGames > 0 ? (double)WinCount / TotalGames : 0.0;
}