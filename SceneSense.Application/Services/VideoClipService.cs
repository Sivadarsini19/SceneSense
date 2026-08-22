using Microsoft.AspNetCore.Hosting;
using SceneSense.Application.Interfaces.Services;

namespace SceneSense.Application.Services;

public class VideoClipService : IVideoClipService
{
    private readonly IVideoProcessingService _processingService;
    private readonly string _uploadsPath;

    public VideoClipService(IVideoProcessingService processingService, IWebHostEnvironment env)
    {
        _processingService = processingService;
        _uploadsPath = Path.Combine(env.ContentRootPath, "Uploads");
    }

    public async Task<string> GenerateSceneClipAsync(string videoPath, Guid videoId, Guid sceneId, double startTime, double endTime)
    {
        if (!File.Exists(videoPath))
            throw new InvalidOperationException("A locally available video file is required to generate a scene clip.");

        var directory = Path.Combine(_uploadsPath, "clips", videoId.ToString());
        var clipPath = Path.Combine(directory, $"{sceneId}.mp4");
        if (File.Exists(clipPath) && new FileInfo(clipPath).Length > 0)
            return clipPath;

        Directory.CreateDirectory(directory);
        await _processingService.GenerateClipAsync(videoPath, clipPath, startTime, endTime);
        return clipPath;
    }
}
