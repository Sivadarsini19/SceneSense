using SceneSense.Application.DTOs;
using SceneSense.Domain.Entities;

namespace SceneSense.Application.Interfaces.Services;

public interface IVideoMediaResolver
{
    Task<MediaAccessResult> ResolveAsync(Video video, CancellationToken cancellationToken = default);
}
