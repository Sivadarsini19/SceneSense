using SceneSense.Application.DTOs;
using SceneSense.Application.Exceptions;
using SceneSense.Application.Interfaces.Repositories;
using SceneSense.Application.Interfaces.Services;
using SceneSense.Domain.Entities;

namespace SceneSense.Application.Services;

public class SceneService : ISceneService
{
    private readonly ISceneRepository _sceneRepository;
    private readonly IVideoProcessingService _processingService;
    private readonly IVideoClipService _videoClipService;
    private readonly IVideoMediaResolver _mediaResolver;

    public SceneService(
        ISceneRepository sceneRepository,
        IVideoProcessingService processingService,
        IVideoClipService videoClipService,
        IVideoMediaResolver mediaResolver)
    {
        _sceneRepository = sceneRepository;
        _processingService = processingService;
        _videoClipService = videoClipService;
        _mediaResolver = mediaResolver;
    }

    public async Task<IEnumerable<SceneResponse>> GetByVideoIdAsync(Guid videoId)
    {
        var scenes = await _sceneRepository.GetByVideoIdAsync(videoId);

        return scenes
            .OrderBy(s => s.StartTime)
            .Select(MapToResponse);
    }

    public async Task<SceneResponse?> GetByIdAsync(Guid id)
    {
        var scene = await _sceneRepository.GetByIdAsync(id);
        return scene is null ? null : MapToResponse(scene);
    }

    public async Task<SceneClipFileResponse?> GetClipAsync(Guid sceneId)
    {
        var scene = await _sceneRepository.GetByIdAsync(sceneId);
        if (scene is null)
            return null;

        if (!scene.Video.HasLocalFile)
            throw new MediaProcessingUnavailableException(scene.Video.SourceType.ToString());

        var media = await _mediaResolver.ResolveAsync(scene.Video);
        if (!media.IsAccessible || string.IsNullOrWhiteSpace(media.LocalFilePath))
            return null;

        var clipPath = await _videoClipService.GenerateSceneClipAsync(
            media.LocalFilePath, scene.VideoId, scene.Id, scene.StartTime, scene.EndTime);

        var title = System.Text.RegularExpressions.Regex.Replace(scene.Video.Title.ToLowerInvariant(), @"[^a-z0-9]+", "-").Trim('-');
        var downloadName = $"{(string.IsNullOrWhiteSpace(title) ? "scene" : title)}-scene-{scene.StartTime:F0}-{scene.EndTime:F0}.mp4";
        return new SceneClipFileResponse(clipPath, downloadName);
    }

    public async Task<IEnumerable<SceneSearchResponse>> SearchScenesAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new InvalidOperationException("Search query must not be empty.");

        var keywords = query
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(k => k.ToLowerInvariant())
            .Distinct()
            .ToArray();

        // For a single keyword, push the filter to SQL.
        // For multiple keywords, fetch candidates matching ANY keyword with one
        // SQL query per keyword and union the results in memory. Queries run
        // sequentially because the scoped EF Core DbContext cannot execute them
        // concurrently.
        IEnumerable<Scene> candidates;

        if (keywords.Length == 1)
        {
            candidates = await _sceneRepository.SearchByDescriptionAsync(keywords[0]);
        }
        else
        {
            var results = new List<IEnumerable<Scene>>();
            foreach (var keyword in keywords)
                results.Add(await _sceneRepository.SearchByDescriptionAsync(keyword));

            candidates = results.SelectMany(r => r).DistinctBy(s => s.Id);
        }

        return candidates
            .Where(s => !string.IsNullOrWhiteSpace(s.Description))
            .Select(s => new SceneSearchResponse(
                s.Id,
                s.VideoId,
                s.Video.Title,
                $"/uploads/{Uri.EscapeDataString(Path.GetFileName(s.Video.FilePath))}",
                $"/api/videos/{s.VideoId}/stream",
                s.Video.SourceType.ToString(),
                s.Video.SourceUrl,
                s.StartTime,
                s.EndTime,
                s.ThumbnailPath,
                s.Description,
                s.Summary,
                $"/api/scenes/{s.Id}/download",
                CalculateMatchScore(s.Description!, keywords)))
            .Where(r => r.MatchScore > 0)
            .OrderByDescending(r => r.MatchScore)
            .ToList();
    }

    private static int CalculateMatchScore(string description, string[] keywords)
    {
        var lower = description.ToLowerInvariant();
        return keywords.Count(k => lower.Contains(k));
    }

    private static SceneResponse MapToResponse(Scene s) =>
        new(s.Id, s.VideoId, s.StartTime, s.EndTime, s.ThumbnailPath, s.Description, s.Summary, s.CreatedAt);
}
