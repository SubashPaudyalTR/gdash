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
            .OrderByDescending(s => s.ScoreValue)
            .ThenBy(s => s.CreatedAt)
            .Take(limit)
            .ToListAsync();

        var entries = scores.Select((score, index) => new LeaderboardEntry
        {
            Rank = index + 1,
            PlayerName = score.PlayerName,
            Score = score.ScoreValue,
            CreatedAt = score.CreatedAt
        }).ToList();

        var total = scores.Count;

        return Ok(new LeaderboardResponse
        {
            LevelId = levelId,
            Total = total,
            Entries = entries
        });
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

            // Prune to keep only top 10 scores for this level
            await PruneScoresAsync(request.LevelId);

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

    private async Task PruneScoresAsync(string levelId)
    {
        // Get IDs of scores to delete (everything beyond top 10)
        var scoresToDelete = await _context.Scores
            .Where(s => s.LevelId == levelId)
            .OrderByDescending(s => s.ScoreValue)
            .ThenBy(s => s.CreatedAt)
            .Skip(10)
            .Select(s => s.Id)
            .ToListAsync();

        if (scoresToDelete.Any())
        {
            var scores = await _context.Scores
                .Where(s => scoresToDelete.Contains(s.Id))
                .ToListAsync();

            _context.Scores.RemoveRange(scores);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Pruned {Count} scores for level {LevelId}",
                scoresToDelete.Count, levelId);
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
            .Where(s => s.ScoreValue > score.ScoreValue ||
                       (s.ScoreValue == score.ScoreValue && s.CreatedAt < score.CreatedAt))
            .CountAsync();

        return rank + 1;
    }
}
