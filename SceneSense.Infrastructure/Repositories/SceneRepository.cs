using Microsoft.EntityFrameworkCore;
using SceneSense.Application.Interfaces.Repositories;
using SceneSense.Domain.Entities;
using SceneSense.Infrastructure.Data;

namespace SceneSense.Infrastructure.Repositories;

public class SceneRepository : ISceneRepository
{
    private readonly SceneSenseDbContext _db;

    public SceneRepository(SceneSenseDbContext db) => _db = db;

    public async Task<Scene?> GetByIdAsync(Guid id) =>
        await _db.Scenes
            .Include(s => s.Video)
            .SingleOrDefaultAsync(s => s.Id == id);

    public async Task<IEnumerable<Scene>> GetByVideoIdAsync(Guid videoId) =>
        await _db.Scenes.Where(s => s.VideoId == videoId).ToListAsync();

    public async Task AddAsync(Scene scene)
    {
        _db.Scenes.Add(scene);
        await _db.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<Scene> scenes)
    {
        _db.Scenes.AddRange(scenes);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Scene scene)
    {
        _db.Scenes.Update(scene);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Scene scene)
    {
        _db.Scenes.Remove(scene);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteByVideoIdAsync(Guid videoId)
    {
        var scenes = await _db.Scenes.Where(s => s.VideoId == videoId).ToListAsync();
        if (scenes.Count > 0)
        {
            _db.Scenes.RemoveRange(scenes);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Scene>> SearchByDescriptionAsync(string query) =>
        await _db.Scenes
            .Include(s => s.Video)
            .Where(s => s.Description != null && s.Description.Contains(query))
            .ToListAsync();
}
