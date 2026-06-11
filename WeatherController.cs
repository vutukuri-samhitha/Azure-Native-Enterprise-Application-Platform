using Microsoft.AspNetCore.Mvc;

namespace CloudScale.Controllers;

[ApiController]
[Route("api/weather")]
public class WeatherController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Temperature = 25,
            Condition = "Sunny",
            GeneratedAt = DateTime.UtcNow
        });
    }
}