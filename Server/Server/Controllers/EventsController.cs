using Microsoft.AspNetCore.Mvc;
using Server.Services;
using Server.UnityLeagueApi;

namespace Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
  private readonly IEventQueryService _queryService;
  private readonly IEventCache _cache;

  public EventsController(IEventQueryService queryService, IEventCache cache)
  {
    _queryService = queryService;
    _cache = cache;
  }

  // GET api/events
  [HttpGet]
  [ProducesResponseType(typeof(IEnumerable<Event>), 200)]
  public ActionResult<IEnumerable<Event>> Get(
    [FromQuery] DateTime? from = null,
    [FromQuery] DateTime? to = null,
    [FromQuery] string? format = null,
    [FromQuery] string? category = null,
    [FromQuery] bool? finished = null,
    [FromQuery] string? search = null)
  {
    var data = _queryService.Query(from, to, format, category, finished, search);
    return Ok(data);
  }
}