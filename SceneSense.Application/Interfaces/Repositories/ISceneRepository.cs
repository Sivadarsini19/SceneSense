using SceneSense.Domain.Entities;

namespace SceneSense.Application.Interfaces.Repositories;

public interface ISceneRepository
{
    Task<Scene?> GetByIdAsync(Guid id);
    Task<IEnumerable<Scene>> GetByVideoIdAsync(Guid videoId);
    Task AddAsync(Scene scene);
    Task AddRangeAsync(IEnumerable<Scene> scenes);
    Task UpdateAsync(Scene scene);
    Task DeleteAsync(Scene scene);
    Task DeleteByVideoIdAsync(Guid videoId);
    Task<IEnumerable<Scene>> SearchByDescriptionAsync(string query);
}
