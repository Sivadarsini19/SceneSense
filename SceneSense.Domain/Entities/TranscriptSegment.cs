namespace SceneSense.Domain.Entities;

public class TranscriptSegment
{
    public Guid Id { get; set; }
    public Guid VideoId { get; set; }
    public Guid? SceneId { get; set; }
    public double StartTime { get; set; }
    public double EndTime { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? Language { get; set; }
    public DateTime CreatedAt { get; set; }
    public Video Video { get; set; } = null!;
    public Scene? Scene { get; set; }
}
