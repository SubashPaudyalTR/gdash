using Microsoft.AspNetCore.Mvc;

namespace YuViDash.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LevelsController : ControllerBase
{
    private readonly ILogger<LevelsController> _logger;

    public LevelsController(ILogger<LevelsController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<object[]> GetLevels()
    {
        return Ok(new[]
        {
            new { id = "1", name = "Intro" }
        });
    }

    [HttpGet("{id}")]
    public ActionResult<object> GetLevel(string id)
    {
        if (id != "1")
        {
            return NotFound(new { error = "Level not found" });
        }

        // Level 1: Intro level with simple obstacles
        var level = new
        {
            id = "1",
            name = "Intro",
            gravity = 2000,      // pixels per second squared
            playerSpeed = 300,   // pixels per second
            jumpVelocity = -600, // pixels per second (negative is up)
            tileSize = 40,       // pixels
            obstacles = new[]
            {
                // Starting platform
                new { x = 0, y = 560, w = 800, h = 40, type = "platform", hazard = false },
                
                // First spike at x=400
                new { x = 400, y = 540, w = 40, h = 40, type = "spike", hazard = true },
                
                // Platform after first spike
                new { x = 800, y = 560, w = 400, h = 40, type = "platform", hazard = false },
                
                // Second spike at x=1100
                new { x = 1100, y = 540, w = 40, h = 40, type = "spike", hazard = true },
                
                // Floor extension (was gap)
                new { x = 1200, y = 560, w = 200, h = 40, type = "platform", hazard = false },

                // Platform
                new { x = 1400, y = 560, w = 300, h = 40, type = "platform", hazard = false },
                
                // Floor extension under triple spikes
                new { x = 1700, y = 560, w = 300, h = 40, type = "platform", hazard = false },

                // Triple spikes
                new { x = 1700, y = 540, w = 40, h = 40, type = "spike", hazard = true },
                new { x = 1760, y = 540, w = 40, h = 40, type = "spike", hazard = true },
                new { x = 1820, y = 540, w = 40, h = 40, type = "spike", hazard = true },
                
                // Safe platform
                new { x = 2000, y = 560, w = 500, h = 40, type = "platform", hazard = false },
                
                // Floor extension under elevated platform
                new { x = 2500, y = 560, w = 400, h = 40, type = "platform", hazard = false },

                // Elevated platform (requires jump)
                new { x = 2500, y = 400, w = 300, h = 40, type = "platform", hazard = false },
                
                // Spike below elevated platform
                new { x = 2600, y = 540, w = 40, h = 40, type = "spike", hazard = true },
                
                // Landing platform
                new { x = 2900, y = 560, w = 600, h = 40, type = "platform", hazard = false },
                
                // Floor extension under final spikes
                new { x = 3500, y = 560, w = 400, h = 40, type = "platform", hazard = false },

                // Final challenge - spike field
                new { x = 3500, y = 540, w = 40, h = 40, type = "spike", hazard = true },
                new { x = 3580, y = 540, w = 40, h = 40, type = "spike", hazard = true },
                new { x = 3660, y = 540, w = 40, h = 40, type = "spike", hazard = true },
                new { x = 3740, y = 540, w = 40, h = 40, type = "spike", hazard = true },
                
                // Victory platform
                new { x = 3900, y = 560, w = 1000, h = 40, type = "platform", hazard = false }
            }
        };

        return Ok(level);
    }
}
