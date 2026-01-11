namespace YuViDash.Api.DTOs;

public class SubmitScoreResponse
{
    public Guid Id { get; set; }
    public int Rank { get; set; }
    public bool Accepted { get; set; }
}
