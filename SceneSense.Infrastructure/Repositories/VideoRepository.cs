using Microsoft.EntityFrameworkCore;
using SceneSense.Application.Interfaces.Repositories;
using SceneSense.Domain.Entities;
using SceneSense.Infrastructure.Data;

namespace SceneSense.Infrastructure.Repositories;

public class VideoRepository : IVideoRepository
{
    private readonly SceneSenseDbContext _db;

    public VideoRepository(SceneSenseDbContext db) => _db = db;

    public async Task<Video?> GetByIdAsync(Guid id) =>
        await _db.Videos.FindAsync(id);

    public async Task<IEnumerable<Video>> GetAllAsync() =>
        await _db.Videos.ToListAsync();

    public async Task AddAsync(Video video)
    {
        _db.Videos.Add(video);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Video video)
    {
        _db.Videos.Update(video);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Video video)
    {
        _db.Videos.Remove(video);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(Guid id) =>
        await _db.Videos.AnyAsync(v => v.Id == id);
}
