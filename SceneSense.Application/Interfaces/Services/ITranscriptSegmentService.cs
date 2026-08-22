using SceneSense.Application.DTOs;

namespace SceneSense.Application.Interfaces.Services;

public interface ITranscriptSegmentService
{
    Task<IEnumerable<TranscriptSegmentResponse>> GetByVideoIdAsync(Guid videoId);
    Task<IEnumerable<TranscriptSegmentResponse>> GetBySceneIdAsync(Guid sceneId);
    Task<TranscriptSegmentResponse?> GetByIdAsync(Guid id);
}
