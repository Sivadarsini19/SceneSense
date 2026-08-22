using System.Text.Json;
using SceneSense.Application.DTOs;
using SceneSense.Application.Interfaces.Services;
using SceneSense.Domain.Entities;
using SceneSense.Domain.Enums;

namespace SceneSense.Application.Services;

public class VideoSummaryService : IVideoSummaryService
{
    private readonly IAiTextGenerationService _textGenerationService;

    public VideoSummaryService(IAiTextGenerationService textGenerationService) =>
        _textGenerationService = textGenerationService;

    public async Task<VideoSummaryResult> GenerateVideoSummaryAsync(
        Video video,
        IEnumerable<Scene> scenes,
        IEnumerable<TranscriptSegment> transcriptSegments)
    {
        var transcript = Limit(string.Join(" ", transcriptSegments.OrderBy(t => t.StartTime).Select(t => t.Text)), 12000);
        var visualContext = Limit(string.Join("\n", scenes.OrderBy(s => s.StartTime)
            .Select(s => $"[{s.StartTime:F0}-{s.EndTime:F0}s] {s.Summary ?? s.Description}")), 6000);

        if (string.IsNullOrWhiteSpace(transcript) && string.IsNullOrWhiteSpace(visualContext))
            throw new InvalidOperationException("A video summary requires transcript segments or processed scene descriptions.");

        var prompt = "Create a factual video summary from the supplied evidence. Do not invent facts. " +
            "Classify as one of Educational, Movie, Entertainment, Podcast, Lecture, Tutorial, Other. " +
            "Return JSON only: {\"summary\":string,\"category\":string,\"keyPoints\":[string]}.\n" +
            $"Title: {video.Title}\nTranscript: {(string.IsNullOrWhiteSpace(transcript) ? "Not available." : transcript)}\n" +
            $"Scene context: {(string.IsNullOrWhiteSpace(visualContext) ? "Not available." : visualContext)}";

        var generated = await _textGenerationService.GenerateTextAsync(prompt, 500);
        return Parse(generated);
    }

    private static VideoSummaryResult Parse(string generated)
    {
        var json = generated.Trim().Trim('`').Replace("json\n", string.Empty, StringComparison.OrdinalIgnoreCase).Trim();
        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            var summary = root.GetProperty("summary").GetString();
            if (string.IsNullOrWhiteSpace(summary)) throw new JsonException();
            var categoryText = root.TryGetProperty("category", out var categoryElement) ? categoryElement.GetString() : null;
            var category = Enum.TryParse<VideoCategory>(categoryText, true, out var parsed) ? parsed : VideoCategory.Other;
            var points = root.TryGetProperty("keyPoints", out var pointsElement) && pointsElement.ValueKind == JsonValueKind.Array
                ? pointsElement.EnumerateArray().Select(x => x.GetString()).Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x!).ToArray()
                : Array.Empty<string>();
            return new VideoSummaryResult(summary.Trim(), category, points);
        }
        catch (JsonException)
        {
            return new VideoSummaryResult(generated.Trim(), VideoCategory.Other, Array.Empty<string>());
        }
    }

    private static string Limit(string value, int limit) => value.Length <= limit ? value : value[..limit];
}
