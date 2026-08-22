using SceneSense.Application.DTOs;
using SceneSense.Domain.Entities;

namespace SceneSense.Application.Interfaces.Services;

public interface IVideoSummaryService
{
    Task<VideoSummaryResult> GenerateVideoSummaryAsync(
        Video video,
        IEnumerable<Scene> scenes,
        IEnumerable<TranscriptSegment> transcriptSegments);
}
