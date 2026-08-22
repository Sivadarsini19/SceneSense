using SceneSense.Application.DTOs;
using SceneSense.Application.Interfaces.Repositories;
using SceneSense.Application.Interfaces.Services;
using SceneSense.Domain.Entities;

namespace SceneSense.Application.Services;

public class TranscriptSegmentService : ITranscriptSegmentService
{
    private readonly ITranscriptSegmentRepository _repository;

    public TranscriptSegmentService(ITranscriptSegmentRepository repository) => _repository = repository;

    public async Task<IEnumerable<TranscriptSegmentResponse>> GetByVideoIdAsync(Guid videoId)
    {
        var segments = await _repository.GetByVideoIdAsync(videoId);
        return segments.Select(MapToResponse);
    }

    public async Task<IEnumerable<TranscriptSegmentResponse>> GetBySceneIdAsync(Guid sceneId)
    {
        var segments = await _repository.GetBySceneIdAsync(sceneId);
        return segments.Select(MapToResponse);
    }

    public async Task<TranscriptSegmentResponse?> GetByIdAsync(Guid id)
    {
        var segment = await _repository.GetByIdAsync(id);
        return segment is null ? null : MapToResponse(segment);
    }

    private static TranscriptSegmentResponse MapToResponse(TranscriptSegment t) =>
        new(t.Id, t.VideoId, t.SceneId, t.StartTime, t.EndTime, t.Text, t.Language, t.CreatedAt);
}
