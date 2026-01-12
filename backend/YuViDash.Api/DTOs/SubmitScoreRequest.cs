using System.ComponentModel.DataAnnotations;

namespace YuViDash.Api.DTOs;

public class SubmitScoreRequest
{
    [Required]
    [MaxLength(50)]
    public string LevelId { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    [MaxLength(20)]
    [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Player name must contain only letters, numbers, and spaces")]
    public string PlayerName { get; set; } = string.Empty;

    [Required]
    [Range(0, int.MaxValue)]
    public int Score { get; set; }

    [Range(0, 3600000)] // Max 1 hour in milliseconds
    public int? DurationMs { get; set; }

    [MaxLength(50)]
    public string? ClientBuild { get; set; }
}
