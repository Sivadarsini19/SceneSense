using SceneSense.Application.DTOs;

namespace SceneSense.Application.Interfaces.Services;

public interface ISceneService
{
    Task<IEnumerable<SceneResponse>> GetByVideoIdAsync(Guid videoId);
    Task<SceneResponse?> GetByIdAsync(Guid id);
    Task<SceneClipFileResponse?> GetClipAsync(Guid sceneId);
    Task<IEnumerable<SceneSearchResponse>> SearchScenesAsync(string query);
}
