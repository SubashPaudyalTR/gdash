using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YuViDash.Api.Data;

namespace YuViDash.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly YuViDashDbContext _context;
    private readonly ILogger<HealthController> _logger;

    public HealthController(YuViDashDbContext context, ILogger<HealthController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<object>> GetHealth()
    {
        string dbStatus;
        try
        {
            await _context.Database.CanConnectAsync();
            dbStatus = "ok";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database health check failed");
            dbStatus = "error";
        }

        return Ok(new
        {
            status = "ok",
            version = "1.0.0",
            db = dbStatus,
            timestamp = DateTime.UtcNow
        });
    }
}
