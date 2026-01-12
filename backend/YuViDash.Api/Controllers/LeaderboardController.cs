using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YuViDash.Api.Data;
using YuViDash.Api.DTOs;
using YuViDash.Api.Services;
using YuViDash.Domain.Entities;

namespace YuViDash.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeaderboardController : ControllerBase
{
    private readonly YuViDashDbContext _context;
    private readonly IProfanityFilter _profanityFilter;
    private readonly ILogger<LeaderboardController> _logger;

    public LeaderboardController(
        YuViDashDbContext context,
        IProfanityFilter profanityFilter,
        ILogger<LeaderboardController> logger)
    {
        _context = context;
        _profanityFilter = profanityFilter;
        _logger = logger;
    }

    [HttpGet("top")]
    public async Task<ActionResult<LeaderboardResponse>> GetTopScores(
        [FromQuery] string levelId = "1",
        [FromQuery] int limit = 10)
    {
        if (limit < 1 || limit > 10)
        {
            limit = 10;
        }

        var scores = await _context.Scores
            .Where(s => s.LevelId == levelId)
            .GroupBy(s => s.PlayerName)
            .Select(g => g.OrderByDescending(s => s.ScoreValue).First())
            .OrderByDescending(s => s.ScoreValue)
            .Take(limit)
            .ToListAsync();

        var entries = scores.Select((score, index) => new LeaderboardEntry
        {
            Rank = index + 1,
            PlayerName = score.PlayerName,
            Score = score.ScoreValue,
            CreatedAt = score.CreatedAt
        }).ToList();

        return Ok(new LeaderboardResponse
        {
            LevelId = levelId,
            Total = entries.Count,
            Entries = entries
        });
    }

    [HttpGet("player/{playerName}/highest")]
    public async Task<ActionResult<int>> GetPlayerHighestScore(
        string playerName,
        [FromQuery] string levelId = "1")
    {
        var highestScore = await _context.Scores
            .Where(s => s.PlayerName.ToLower() == playerName.ToLower() && s.LevelId == levelId)
            .OrderByDescending(s => s.ScoreValue)
            .Select(s => s.ScoreValue)
            .FirstOrDefaultAsync();

        return Ok(highestScore);
    }

    [HttpPost("scores")]
    public async Task<ActionResult<SubmitScoreResponse>> SubmitScore(
        [FromBody] SubmitScoreRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Profanity check
        if (_profanityFilter.ContainsProfanity(request.PlayerName))
        {
            return BadRequest(new { error = "Player name contains inappropriate content" });
        }

        // Create new score entity
        var score = new Score
        {
            Id = Guid.NewGuid(),
            LevelId = request.LevelId,
            PlayerName = request.PlayerName,
            ScoreValue = request.Score,
            DurationMs = request.DurationMs,
            CreatedAt = DateTime.UtcNow,
            ClientBuild = request.ClientBuild
        };

        try
        {
            // Add score to database
            _context.Scores.Add(score);
            await _context.SaveChangesAsync();

            // Calculate rank
            var rank = await CalculateRankAsync(score.Id, request.LevelId);

            _logger.LogInformation(
                "Score submitted: Player={PlayerName}, Level={LevelId}, Score={Score}, Rank={Rank}",
                request.PlayerName, request.LevelId, request.Score, rank);

            return CreatedAtAction(
                nameof(GetTopScores),
                new { levelId = request.LevelId },
                new SubmitScoreResponse
                {
                    Id = score.Id,
                    Rank = rank,
                    Accepted = true
                });
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to submit score");
            return StatusCode(500, new { error = "Failed to submit score" });
        }
    }

    private async Task<int> CalculateRankAsync(Guid scoreId, string levelId)
    {
        var score = await _context.Scores.FindAsync(scoreId);
        if (score == null)
        {
            return 0;
        }

        var rank = await _context.Scores
            .Where(s => s.LevelId == levelId)
            .GroupBy(s => s.PlayerName)
            .Select(g => g.Max(s => s.ScoreValue))
            .Where(maxScore => maxScore > score.ScoreValue)
            .CountAsync();

        return rank + 1;
    }
}
