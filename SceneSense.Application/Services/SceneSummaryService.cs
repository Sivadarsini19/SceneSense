using SceneSense.Application.Interfaces.Services;
using SceneSense.Domain.Entities;

namespace SceneSense.Application.Services;

public class SceneSummaryService : ISceneSummaryService
{
    private readonly IAiTextGenerationService _textGenerationService;

    public SceneSummaryService(IAiTextGenerationService textGenerationService) =>
        _textGenerationService = textGenerationService;

    public async Task<string> GenerateSceneSummaryAsync(Scene scene, IEnumerable<TranscriptSegment> transcriptSegments)
    {
        var transcript = string.Join(" ", transcriptSegments
            .Where(t => t.EndTime >= scene.StartTime && t.StartTime <= scene.EndTime)
            .OrderBy(t => t.StartTime)
            .Select(t => t.Text));

        var prompt = $"Summarize this video scene in one or two factual sentences. " +
            "Use only the supplied visual caption and transcript. Do not invent people, actions, or context.\n" +
            $"Visual caption: {scene.Description ?? "No visual caption available."}\n" +
            $"Transcript for this time range: {(string.IsNullOrWhiteSpace(transcript) ? "Not available." : transcript)}";

        return (await _textGenerationService.GenerateTextAsync(prompt, 120)).Trim();
    }
}
