using SceneSense.Application.DTOs;

namespace SceneSense.Application.Interfaces.Services;

public interface IVideoSourceService
{
    Task<VideoSourceMetadata> ResolveAsync(Uri sourceUrl, CancellationToken cancellationToken = default);
}
