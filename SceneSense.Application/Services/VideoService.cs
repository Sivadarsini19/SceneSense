using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using SceneSense.Application.DTOs;
using SceneSense.Application.Exceptions;
using SceneSense.Application.Interfaces.Repositories;
using SceneSense.Application.Interfaces.Services;
using SceneSense.Domain.Entities;
using SceneSense.Domain.Enums;
using System.Text.Json;

namespace SceneSense.Application.Services;

public class VideoService : IVideoService
{
    private readonly IVideoRepository _videoRepository;
    private readonly ISceneRepository _sceneRepository;
    private readonly IVideoProcessingService _processingService;
    private readonly ISceneUnderstandingService _sceneUnderstandingService;
    private readonly ITranscriptSegmentRepository _transcriptRepository;
    private readonly IVideoSourceService _videoSourceService;
    private readonly ISceneSummaryService _sceneSummaryService;
    private readonly IVideoSummaryService _videoSummaryService;
    private readonly IVideoMediaResolver _mediaResolver;
    private readonly string _uploadsPath;

    private static readonly HashSet<string> AllowedExtensions = [".mp4", ".avi", ".mov", ".mkv"];

    public VideoService(
        IVideoRepository videoRepository,
        ISceneRepository sceneRepository,
        IVideoProcessingService processingService,
        ISceneUnderstandingService sceneUnderstandingService,
        ITranscriptSegmentRepository transcriptRepository,
        IVideoSourceService videoSourceService,
        ISceneSummaryService sceneSummaryService,
        IVideoSummaryService videoSummaryService,
        IVideoMediaResolver mediaResolver,
        IWebHostEnvironment env)
    {
        _videoRepository = videoRepository;
        _sceneRepository = sceneRepository;
        _processingService = processingService;
        _sceneUnderstandingService = sceneUnderstandingService;
        _transcriptRepository = transcriptRepository;
        _videoSourceService = videoSourceService;
        _sceneSummaryService = sceneSummaryService;
        _videoSummaryService = videoSummaryService;
        _mediaResolver = mediaResolver;
        _uploadsPath = Path.Combine(env.ContentRootPath, "Uploads");
        Directory.CreateDirectory(_uploadsPath);
    }

    public async Task<VideoResponse> UploadVideoAsync(IFormFile file, string title)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            throw new InvalidOperationException($"File type '{ext}' is not allowed.");

        var fileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(_uploadsPath, fileName);

        await using (var stream = File.Create(filePath))
            await file.CopyToAsync(stream);

        var video = new Video
        {
            Id = Guid.NewGuid(),
            Slug = GenerateSlug(title),
            Title = title,
            FileName = file.FileName,
            FilePath = filePath,
            FileSize = file.Length,
            SourceType = VideoSourceType.LocalUpload,
            HasLocalFile = true,
            Status = VideoStatus.Uploaded,
            UploadedAt = DateTime.UtcNow
        };

        await _videoRepository.AddAsync(video);
        return MapToResponse(video);
    }

    public async Task<VideoResponse> UploadVideoFromUrlAsync(CreateVideoFromUrlRequest request)
        => await CreateVideoFromSourceAsync(new CreateVideoFromSourceRequest(request.Url, request.Title));

    public async Task<VideoResponse> CreateVideoFromSourceAsync(CreateVideoFromSourceRequest request)
    {
        if (!Uri.TryCreate(request.Url, UriKind.Absolute, out var videoUri) ||
            (videoUri.Scheme != Uri.UriSchemeHttp && videoUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException("Url must be a valid HTTP or HTTPS URL.");
        }

        var source = await _videoSourceService.ResolveAsync(videoUri);
        var title = string.IsNullOrWhiteSpace(request.Title)
            ? source.Title ?? $"{source.Provider} video"
            : request.Title;

        var video = new Video
        {
            Id = Guid.NewGuid(),
            Slug = GenerateSlug(title),
            Title = title,
            FileName = source.ExternalVideoId is null ? "external-reference" : $"{source.Provider}-{source.ExternalVideoId}",
            FilePath = string.Empty,
            FileSize = 0,
            SourceType = source.SourceType,
            SourceUrl = source.SourceUrl,
            ExternalVideoId = source.ExternalVideoId,
            Provider = source.Provider,
            ExternalThumbnailUrl = source.ThumbnailUrl,
            ChannelName = source.ChannelName,
            HasLocalFile = false,
            Status = VideoStatus.ExternalReference,
            UploadedAt = DateTime.UtcNow
        };

        await _videoRepository.AddAsync(video);
        return MapToResponse(video);
    }

    public async Task<IEnumerable<VideoResponse>> GetAllVideosAsync()
    {
        var videos = await _videoRepository.GetAllAsync();
        return videos.Select(MapToResponse);
    }

    public async Task<VideoResponse?> GetVideoByIdAsync(Guid id)
    {
        var video = await _videoRepository.GetByIdAsync(id);
        return video is null ? null : MapToResponse(video);
    }

    public async Task<VideoFileResponse?> GetVideoFileAsync(Guid id)
    {
        var video = await _videoRepository.GetByIdAsync(id);
        if (video is null || !video.HasLocalFile)
            return null;

        var media = await _mediaResolver.ResolveAsync(video);
        return !media.IsAccessible || string.IsNullOrWhiteSpace(media.LocalFilePath)
            ? null
            : new VideoFileResponse(media.LocalFilePath);
    }

    public async Task<VideoSummaryResponse?> GetVideoSummaryAsync(Guid id, bool regenerate = false)
    {
        var video = await _videoRepository.GetByIdAsync(id);
        if (video is null) return null;
        if (!regenerate && !string.IsNullOrWhiteSpace(video.Summary) && video.SummaryGeneratedAt.HasValue)
            return MapToSummaryResponse(video);

        var scenes = await _sceneRepository.GetByVideoIdAsync(id);
        var transcripts = await _transcriptRepository.GetByVideoIdAsync(id);
        var result = await _videoSummaryService.GenerateVideoSummaryAsync(video, scenes, transcripts);
        video.Summary = result.Summary;
        video.Category = result.Category;
        video.SummaryKeyPoints = JsonSerializer.Serialize(result.KeyPoints);
        video.SummaryGeneratedAt = DateTime.UtcNow;
        video.UpdatedAt = DateTime.UtcNow;
        await _videoRepository.UpdateAsync(video);
        return MapToSummaryResponse(video);
    }

    public async Task<VideoResponse?> UpdateVideoTitleAsync(Guid id, UpdateVideoRequest request)
    {
        var video = await _videoRepository.GetByIdAsync(id);
        if (video is null) return null;
        video.Title = request.Title;
        video.UpdatedAt = DateTime.UtcNow;
        await _videoRepository.UpdateAsync(video);
        return MapToResponse(video);
    }

    public async Task<bool> DeleteVideoAsync(Guid id)
    {
        var video = await _videoRepository.GetByIdAsync(id);
        if (video is null) return false;
        if (video.HasLocalFile && File.Exists(video.FilePath)) File.Delete(video.FilePath);
        await _videoRepository.DeleteAsync(video);
        return true;
    }

    public async Task<VideoResponse?> ResolveVideoAsync(Guid id)
    {
        var video = await _videoRepository.GetByIdAsync(id);
        if (video is null) return null;

        if (video.HasLocalFile)
        {
            var media = await _mediaResolver.ResolveAsync(video);
            if (media.IsAccessible && !string.IsNullOrWhiteSpace(media.LocalFilePath))
                return MapToResponse(video);
            // Attempt to re-resolve below if the current file is missing
        }

        var result = await _mediaResolver.ResolveAsync(video);
        if (!result.IsAccessible)
            throw new InvalidOperationException(result.ErrorMessage ?? "Unable to resolve media for this video.");

        // Persist the resolved local file information so subsequent processing can proceed.
        video.FilePath = result.LocalFilePath!;
        if (File.Exists(video.FilePath))
            video.FileSize = new FileInfo(video.FilePath).Length;
        video.HasLocalFile = true;
        video.Status = VideoStatus.Uploaded;
        video.UpdatedAt = DateTime.UtcNow;
        await _videoRepository.UpdateAsync(video);

        return MapToResponse(video);
    }

    public async Task<VideoStatusResponse?> StartProcessingAsync(Guid id)
    {
        var video = await _videoRepository.GetByIdAsync(id);
        if (video is null) return null;
        if (!video.HasLocalFile)
            throw new MediaProcessingUnavailableException(video.SourceType.ToString());

        var media = await _mediaResolver.ResolveAsync(video);
        if (!media.IsAccessible || string.IsNullOrWhiteSpace(media.LocalFilePath))
            throw new InvalidOperationException("The locally uploaded media file is no longer available.");

        var mediaPath = media.LocalFilePath;

        video.Status = VideoStatus.Processing;
        video.UpdatedAt = DateTime.UtcNow;
        await _videoRepository.UpdateAsync(video);

        try
        {
            var duration = await _processingService.GetVideoDurationAsync(mediaPath);
            video.Duration = duration;

            await _sceneRepository.DeleteByVideoIdAsync(video.Id);

            var scenes = GenerateScenes(video.Id, duration ?? 0);

            var transcripts = await _transcriptRepository.GetByVideoIdAsync(video.Id);
            foreach (var scene in scenes)
            {
                var timestamp = (scene.StartTime + scene.EndTime) / 2;

                scene.ThumbnailPath = await _processingService.GenerateThumbnailAsync(
                    mediaPath, video.Id, scene.Id, timestamp);

                // Convert the relative URL back to the physical path for AI analysis.
                // ThumbnailPath is stored as: /uploads/thumbnails/{videoId}/{sceneId}.jpg
                // Physical path is:           {ContentRoot}/Uploads/Thumbnails/{videoId}/{sceneId}.jpg
                var physicalImagePath = Path.Combine(
                    _uploadsPath,
                    "Thumbnails",
                    video.Id.ToString(),
                    $"{scene.Id}.jpg");

                scene.Description = await _sceneUnderstandingService
                    .GenerateSceneDescriptionAsync(physicalImagePath);
                scene.Summary = await _sceneSummaryService.GenerateSceneSummaryAsync(scene, transcripts);
                scene.SummaryGeneratedAt = DateTime.UtcNow;
            }

            await _sceneRepository.AddRangeAsync(scenes);

            var transcriptsToLink = transcripts
                .Select(transcript => new
                {
                    Transcript = transcript,
                    Scene = scenes
                        .Select(scene => new
                        {
                            Scene = scene,
                            Overlap = Math.Min(transcript.EndTime, scene.EndTime) - Math.Max(transcript.StartTime, scene.StartTime)
                        })
                        .Where(match => match.Overlap > 0)
                        .OrderByDescending(match => match.Overlap)
                        .Select(match => match.Scene)
                        .FirstOrDefault()
                })
                .Where(match => match.Scene is not null)
                .ToList();

            foreach (var match in transcriptsToLink)
                match.Transcript.SceneId = match.Scene!.Id;

            if (transcriptsToLink.Count > 0)
                await _transcriptRepository.UpdateRangeAsync(transcriptsToLink.Select(match => match.Transcript));

            var summary = await _videoSummaryService.GenerateVideoSummaryAsync(video, scenes, transcripts);
            video.Summary = summary.Summary;
            video.Category = summary.Category;
            video.SummaryKeyPoints = JsonSerializer.Serialize(summary.KeyPoints);
            video.SummaryGeneratedAt = DateTime.UtcNow;

            video.Status = VideoStatus.Processed;
            video.UpdatedAt = DateTime.UtcNow;
            await _videoRepository.UpdateAsync(video);

            return new VideoStatusResponse(video.Id, video.Status.ToString(), 100);
        }
        catch
        {
            video.Status = VideoStatus.Failed;
            video.UpdatedAt = DateTime.UtcNow;
            await _videoRepository.UpdateAsync(video);
            throw;
        }
    }

    private static List<Scene> GenerateScenes(Guid videoId, double duration)
    {
        const double sceneLength = 10.0;
        var scenes = new List<Scene>();
        var start = 0.0;

        while (start < duration)
        {
            var end = Math.Min(start + sceneLength, duration);
            scenes.Add(new Scene
            {
                Id = Guid.NewGuid(),
                VideoId = videoId,
                StartTime = start,
                EndTime = end,
                CreatedAt = DateTime.UtcNow
            });
            start = end;
        }

        return scenes;
    }

    public async Task<VideoStatusResponse?> GetVideoStatusAsync(Guid id)
    {
        var video = await _videoRepository.GetByIdAsync(id);
        return video is null ? null : new VideoStatusResponse(video.Id, video.Status.ToString(), 0);
    }

    private static VideoResponse MapToResponse(Video v) =>
        new(v.Id, v.Slug, v.Title, v.FileName, v.FileSize, v.Duration, v.Status.ToString(),
            v.SourceType.ToString(), v.SourceUrl, v.ExternalVideoId, v.Provider, v.ExternalThumbnailUrl,
            v.ChannelName, v.HasLocalFile, v.HasLocalFile ? $"/api/videos/{v.Id}/stream" : null,
            GetEmbedUrl(v), v.Category?.ToString(), v.UploadedAt, v.UpdatedAt);

    private static VideoSummaryResponse MapToSummaryResponse(Video video) =>
        new(video.Id, video.Summary!, (video.Category ?? VideoCategory.Other).ToString(),
            string.IsNullOrWhiteSpace(video.SummaryKeyPoints) ? Array.Empty<string>() : JsonSerializer.Deserialize<string[]>(video.SummaryKeyPoints) ?? Array.Empty<string>(),
            video.SummaryGeneratedAt!.Value);

    private static string GenerateSlug(string title)
    {
        var slug = title.ToLowerInvariant();
        slug = System.Text.RegularExpressions.Regex.Replace(slug, @"[^a-z0-9\s-]", "");
        slug = System.Text.RegularExpressions.Regex.Replace(slug, @"\s+", "-").Trim('-');
        slug = slug.Length > 40 ? slug[..40] : slug;
        var suffix = Guid.NewGuid().ToString("N")[..6];
        return $"{slug}-{suffix}";
    }

    private static string? GetEmbedUrl(Video video) =>
        video.SourceType == VideoSourceType.YouTube && !string.IsNullOrWhiteSpace(video.ExternalVideoId)
            ? $"https://www.youtube.com/embed/{Uri.EscapeDataString(video.ExternalVideoId)}"
            : null;
}
