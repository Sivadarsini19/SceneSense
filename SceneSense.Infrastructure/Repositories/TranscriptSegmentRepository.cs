using Microsoft.EntityFrameworkCore;
using SceneSense.Application.Interfaces.Repositories;
using SceneSense.Domain.Entities;
using SceneSense.Infrastructure.Data;

namespace SceneSense.Infrastructure.Repositories;

public class TranscriptSegmentRepository : ITranscriptSegmentRepository
{
    private readonly SceneSenseDbContext _db;

    public TranscriptSegmentRepository(SceneSenseDbContext db) => _db = db;

    public async Task<TranscriptSegment?> GetByIdAsync(Guid id) =>
        await _db.TranscriptSegments.FindAsync(id);

    public async Task<IEnumerable<TranscriptSegment>> GetByVideoIdAsync(Guid videoId) =>
        await _db.TranscriptSegments.Where(t => t.VideoId == videoId).ToListAsync();

    public async Task<IEnumerable<TranscriptSegment>> GetBySceneIdAsync(Guid sceneId) =>
        await _db.TranscriptSegments.Where(t => t.SceneId == sceneId).ToListAsync();

    public async Task AddAsync(TranscriptSegment segment)
    {
        _db.TranscriptSegments.Add(segment);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(TranscriptSegment segment)
    {
        _db.TranscriptSegments.Update(segment);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateRangeAsync(IEnumerable<TranscriptSegment> segments)
    {
        _db.TranscriptSegments.UpdateRange(segments);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(TranscriptSegment segment)
    {
        _db.TranscriptSegments.Remove(segment);
        await _db.SaveChangesAsync();
    }
}
