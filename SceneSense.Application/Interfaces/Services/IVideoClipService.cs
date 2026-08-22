namespace SceneSense.Application.Interfaces.Services;

public interface IVideoClipService
{
    Task<string> GenerateSceneClipAsync(string videoPath, Guid videoId, Guid sceneId, double startTime, double endTime);
}
