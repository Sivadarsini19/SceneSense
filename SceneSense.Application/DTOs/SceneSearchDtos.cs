namespace SceneSense.Application.DTOs;

public record SceneSearchResponse(
    Guid Id,
    Guid VideoId,
    string VideoTitle,
    string VideoUrl,
    string VideoStreamUrl,
    string SourceType,
    string? SourceUrl,
    double StartTime,
    double EndTime,
    string? ThumbnailPath,
    string? Description,
    string? SceneSummary,
    string ClipDownloadUrl,
    int MatchScore
);
