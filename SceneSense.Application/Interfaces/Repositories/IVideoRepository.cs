using SceneSense.Domain.Entities;

namespace SceneSense.Application.Interfaces.Repositories;

public interface IVideoRepository
{
    Task<Video?> GetByIdAsync(Guid id);
    Task<IEnumerable<Video>> GetAllAsync();
    Task AddAsync(Video video);
    Task UpdateAsync(Video video);
    Task DeleteAsync(Video video);
    Task<bool> ExistsAsync(Guid id);
}
