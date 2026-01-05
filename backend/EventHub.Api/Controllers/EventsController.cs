using Microsoft.AspNetCore.Mvc;

namespace EventHub.Api.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController : ControllerBase
{
    [HttpPost]
    public IActionResult Create()
    {
        return Created("", new { message = "Event received" });
    }
}
