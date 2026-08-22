using SceneSense.Domain.Enums;

namespace SceneSense.Application.DTOs;

public record VideoResponse(
    Guid Id,
    string Slug,
    string Title,
    string FileName,
    long FileSize,
    double? Duration,
    string Status,
    string SourceType,
    string? SourceUrl,
    string? ExternalVideoId,
    string? Provider,
    string? ThumbnailUrl,
    string? ChannelName,
    bool HasLocalFile,
    string? PlaybackUrl,
    string? EmbedUrl,
    string? Category,
    DateTime UploadedAt,
    DateTime? UpdatedAt
);

public record UpdateVideoRequest(string Title);

public record VideoStatusResponse(Guid VideoId, string Status, int Progress);

public record CreateVideoFromUrlRequest(string? Title, string? Url);

public record CreateVideoFromSourceRequest(string? Url, string? Title);

// Used internally by the API controller to stream a file without exposing its
// physical path in a JSON response.
public record VideoFileResponse(string FilePath);

public record VideoSummaryResponse(
    Guid VideoId,
    string Summary,
    string Type,
    IReadOnlyList<string> KeyPoints,
    DateTime GeneratedAt);

public record VideoSummaryResult(string Summary, VideoCategory Category, IReadOnlyList<string> KeyPoints);

public record VideoSourceValidationResult(bool IsValid, string? ErrorMessage = null);

public record VideoSourceMetadata(
    VideoSourceType SourceType,
    string SourceUrl,
    string Provider,
    string? ExternalVideoId,
    string? Title,
    string? ThumbnailUrl,
    string? ChannelName,
    string? EmbedUrl);

public record MediaAccessResult(bool IsAccessible, string? LocalFilePath, string? MediaType = null, string? ErrorMessage = null);
