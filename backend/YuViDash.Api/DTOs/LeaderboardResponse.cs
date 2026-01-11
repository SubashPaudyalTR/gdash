namespace YuViDash.Api.DTOs;

public class LeaderboardResponse
{
    public string LevelId { get; set; } = string.Empty;
    public int Total { get; set; }
    public List<LeaderboardEntry> Entries { get; set; } = new();
}

public class LeaderboardEntry
{
    public int Rank { get; set; }
    public string PlayerName { get; set; } = string.Empty;
    public int Score { get; set; }
    public DateTime CreatedAt { get; set; }
}
