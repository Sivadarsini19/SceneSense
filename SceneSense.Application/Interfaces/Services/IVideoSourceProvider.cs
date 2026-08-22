using SceneSense.Application.DTOs;

namespace SceneSense.Application.Interfaces.Services;

public interface IVideoSourceProvider
{
    bool CanHandle(Uri sourceUrl);
    Task<VideoSourceValidationResult> ValidateAsync(Uri sourceUrl, CancellationToken cancellationToken = default);
    Task<VideoSourceMetadata> GetSourceMetadataAsync(Uri sourceUrl, CancellationToken cancellationToken = default);
    Task<MediaAccessResult> ResolveMediaAsync(Uri sourceUrl, string uploadsPath, CancellationToken cancellationToken = default);
}
