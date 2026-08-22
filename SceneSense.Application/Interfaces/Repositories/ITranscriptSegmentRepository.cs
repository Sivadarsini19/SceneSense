using SceneSense.Domain.Entities;

namespace SceneSense.Application.Interfaces.Repositories;

public interface ITranscriptSegmentRepository
{
    Task<TranscriptSegment?> GetByIdAsync(Guid id);
    Task<IEnumerable<TranscriptSegment>> GetByVideoIdAsync(Guid videoId);
    Task<IEnumerable<TranscriptSegment>> GetBySceneIdAsync(Guid sceneId);
    Task AddAsync(TranscriptSegment segment);
    Task UpdateAsync(TranscriptSegment segment);
    Task UpdateRangeAsync(IEnumerable<TranscriptSegment> segments);
    Task DeleteAsync(TranscriptSegment segment);
}
