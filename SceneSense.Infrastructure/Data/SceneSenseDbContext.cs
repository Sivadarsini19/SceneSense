using Microsoft.EntityFrameworkCore;
using SceneSense.Domain.Entities;
using SceneSense.Domain.Enums;

namespace SceneSense.Infrastructure.Data;

public class SceneSenseDbContext : DbContext
{
    public SceneSenseDbContext(DbContextOptions<SceneSenseDbContext> options) : base(options) { }

    public DbSet<Video> Videos => Set<Video>();
    public DbSet<Scene> Scenes => Set<Scene>();
    public DbSet<TranscriptSegment> TranscriptSegments => Set<TranscriptSegment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Video>(e =>
        {
            e.HasKey(v => v.Id);
            e.Property(v => v.Slug).IsRequired().HasMaxLength(100);
            e.HasIndex(v => v.Slug).IsUnique();
            e.Property(v => v.Title).IsRequired().HasMaxLength(500);
            e.Property(v => v.FileName).IsRequired().HasMaxLength(255);
            e.Property(v => v.FilePath).IsRequired().HasMaxLength(1000);
            e.Property(v => v.Status).HasConversion<string>();
            e.Property(v => v.SourceType).HasConversion<string>().HasDefaultValue(VideoSourceType.LocalUpload);
            e.Property(v => v.SourceUrl).HasMaxLength(2000);
            e.Property(v => v.ExternalVideoId).HasMaxLength(255);
            e.Property(v => v.Provider).HasMaxLength(100);
            e.Property(v => v.ExternalThumbnailUrl).HasMaxLength(2000);
            e.Property(v => v.ChannelName).HasMaxLength(500);
            e.Property(v => v.HasLocalFile).HasDefaultValue(true);
            e.Property(v => v.Summary).HasMaxLength(8000);
            e.Property(v => v.SummaryKeyPoints).HasMaxLength(4000);
            e.Property(v => v.Category).HasConversion<string>();
        });

        modelBuilder.Entity<Scene>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.ThumbnailPath).HasMaxLength(1000);
            e.Property(s => s.Description).HasMaxLength(2000);
            e.Property(s => s.Summary).HasMaxLength(4000);
            e.HasOne(s => s.Video)
             .WithMany(v => v.Scenes)
             .HasForeignKey(s => s.VideoId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TranscriptSegment>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Text).IsRequired().HasMaxLength(5000);
            e.Property(t => t.Language).HasMaxLength(10);
            e.HasOne(t => t.Video)
             .WithMany(v => v.TranscriptSegments)
             .HasForeignKey(t => t.VideoId)
             .OnDelete(DeleteBehavior.NoAction);
            e.HasOne(t => t.Scene)
             .WithMany()
             .HasForeignKey(t => t.SceneId)
             .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
