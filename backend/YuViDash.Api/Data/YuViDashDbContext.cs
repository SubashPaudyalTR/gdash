using Microsoft.EntityFrameworkCore;
using YuViDash.Domain.Entities;

namespace YuViDash.Api.Data;

public class YuViDashDbContext : DbContext
{
    public YuViDashDbContext(DbContextOptions<YuViDashDbContext> options)
        : base(options)
    {
    }

    public DbSet<Score> Scores { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Score>(entity =>
        {
            entity.ToTable("scores");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(e => e.LevelId)
                .HasColumnName("level_id")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.PlayerName)
                .HasColumnName("player_name")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(e => e.ScoreValue)
                .HasColumnName("score")
                .IsRequired();

            entity.Property(e => e.DurationMs)
                .HasColumnName("duration_ms");

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            entity.Property(e => e.ClientBuild)
                .HasColumnName("client_build")
                .HasMaxLength(50);

            // Index for efficient leaderboard queries
            entity.HasIndex(e => new { e.LevelId, e.ScoreValue, e.CreatedAt })
                .HasDatabaseName("idx_scores_ranking");

            // Check constraint for alphanumeric player name (including spaces)
            entity.HasCheckConstraint("CK_PlayerName_Alphanumeric", 
                "player_name ~ '^[A-Za-z0-9 ]+$'");

            // Check constraint for non-negative score
            entity.HasCheckConstraint("CK_Score_NonNegative", 
                "score >= 0");
        });
    }
}
