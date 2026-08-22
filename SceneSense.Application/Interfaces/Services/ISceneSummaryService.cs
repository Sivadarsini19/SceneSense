using SceneSense.Domain.Entities;

namespace SceneSense.Application.Interfaces.Services;

public interface ISceneSummaryService
{
    Task<string> GenerateSceneSummaryAsync(Scene scene, IEnumerable<TranscriptSegment> transcriptSegments);
}
