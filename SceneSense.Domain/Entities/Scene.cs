namespace SceneSense.Domain.Entities;

public class Scene
{
    public Guid Id { get; set; }
    public Guid VideoId { get; set; }
    public double StartTime { get; set; }
    public double EndTime { get; set; }
    public string? ThumbnailPath { get; set; }
    public string? Description { get; set; }
    public string? Summary { get; set; }
    public DateTime? SummaryGeneratedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public Video Video { get; set; } = null!;
}
