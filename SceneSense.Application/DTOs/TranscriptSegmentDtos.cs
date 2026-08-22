namespace SceneSense.Application.DTOs;

public record TranscriptSegmentResponse(
    Guid Id,
    Guid VideoId,
    Guid? SceneId,
    double StartTime,
    double EndTime,
    string Text,
    string? Language,
    DateTime CreatedAt
);
