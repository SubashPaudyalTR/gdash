namespace YuViDash.Domain.Entities;

public class Score
{
    public Guid Id { get; set; }
    public string LevelId { get; set; } = string.Empty;
    public string PlayerName { get; set; } = string.Empty;
    public int ScoreValue { get; set; }
    public int? DurationMs { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? ClientBuild { get; set; }
}
