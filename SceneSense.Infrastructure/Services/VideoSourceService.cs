using SceneSense.Application.DTOs;
using SceneSense.Application.Interfaces.Services;

namespace SceneSense.Infrastructure.Services;

public sealed class VideoSourceService : IVideoSourceService
{
    private readonly IReadOnlyList<IVideoSourceProvider> _providers;

    public VideoSourceService(IEnumerable<IVideoSourceProvider> providers) => _providers = providers.ToList();

    public async Task<VideoSourceMetadata> ResolveAsync(Uri sourceUrl, CancellationToken cancellationToken = default)
    {
        var provider = _providers.FirstOrDefault(candidate => candidate.CanHandle(sourceUrl))
            ?? throw new InvalidOperationException("No video source provider can handle this URL.");

        var validation = await provider.ValidateAsync(sourceUrl, cancellationToken);
        if (!validation.IsValid)
            throw new InvalidOperationException(validation.ErrorMessage ?? "The video source URL is invalid.");

        return await provider.GetSourceMetadataAsync(sourceUrl, cancellationToken);
    }
}
