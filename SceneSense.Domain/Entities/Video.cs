using SceneSense.Domain.Enums;

namespace SceneSense.Domain.Entities;

public class Video
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public VideoSourceType SourceType { get; set; } = VideoSourceType.LocalUpload;
    public string? SourceUrl { get; set; }
    public string? ExternalVideoId { get; set; }
    public string? Provider { get; set; }
    public string? ExternalThumbnailUrl { get; set; }
    public string? ChannelName { get; set; }
    public bool HasLocalFile { get; set; } = true;
    public double? Duration { get; set; }
    public VideoStatus Status { get; set; }
    public string? Summary { get; set; }
    public string? SummaryKeyPoints { get; set; }
    public VideoCategory? Category { get; set; }
    public DateTime? SummaryGeneratedAt { get; set; }
    public DateTime UploadedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public ICollection<Scene> Scenes { get; set; } = new List<Scene>();
    public ICollection<TranscriptSegment> TranscriptSegments { get; set; } = new List<TranscriptSegment>();
}
