namespace SceneSense.Application.Interfaces.Services;

public interface IVideoProcessingService
{
    Task<double?> GetVideoDurationAsync(string filePath);
    Task<string> GenerateThumbnailAsync(string videoPath, Guid videoId, Guid sceneId, double timestamp);
    Task GenerateClipAsync(string videoPath, string outputPath, double startTime, double endTime);
}
