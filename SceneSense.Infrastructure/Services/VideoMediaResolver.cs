using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using SceneSense.Application.DTOs;
using SceneSense.Application.Interfaces.Services;
using SceneSense.Domain.Entities;

namespace SceneSense.Infrastructure.Services;

public sealed class VideoMediaResolver : IVideoMediaResolver
{
    private readonly IReadOnlyList<IVideoSourceProvider> _providers;
    private readonly string _uploadsPath;

    public VideoMediaResolver(IEnumerable<IVideoSourceProvider> providers, IWebHostEnvironment env)
    {
        _providers = providers.ToList();
        _uploadsPath = Path.Combine(env.ContentRootPath, "Uploads");
        Directory.CreateDirectory(_uploadsPath);
    }

    public async Task<MediaAccessResult> ResolveAsync(Video video, CancellationToken cancellationToken = default)
    {
        if (video.HasLocalFile && !string.IsNullOrWhiteSpace(video.FilePath) && File.Exists(video.FilePath))
            return new MediaAccessResult(true, video.FilePath);

        if (string.IsNullOrWhiteSpace(video.SourceUrl))
            return new MediaAccessResult(false, null, null, "No source URL available to resolve media.");

        if (!Uri.TryCreate(video.SourceUrl, UriKind.Absolute, out var uri))
            return new MediaAccessResult(false, null, null, "Stored source URL is not a valid absolute URL.");

        var provider = _providers.FirstOrDefault(p => p.CanHandle(uri));
        if (provider is null)
            return new MediaAccessResult(false, null, null, "No provider available to resolve this source URL.");

        // Ask the provider to resolve the media into a local file in the uploads directory.
        return await provider.ResolveMediaAsync(uri, _uploadsPath, cancellationToken);
    }
}
