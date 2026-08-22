namespace SceneSense.Application.DTOs;

public record SceneResponse(
    Guid Id,
    Guid VideoId,
    double StartTime,
    double EndTime,
    string? ThumbnailPath,
    string? Description,
    string? Summary,
    DateTime CreatedAt
);

// Used internally by the API controller to stream a generated clip.
public record SceneClipFileResponse(string FilePath, string DownloadFileName);
