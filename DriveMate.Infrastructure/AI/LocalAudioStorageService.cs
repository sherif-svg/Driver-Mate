using DriveMate.Application.Interfaces.AI;
using Microsoft.Extensions.Hosting;

namespace DriveMate.Infrastructure.AI;

public class LocalAudioStorageService : IAudioStorageService
{
    private readonly string _basePath;

    public LocalAudioStorageService(IHostEnvironment env)
    {
        _basePath = Path.Combine(env.ContentRootPath, "Storage", "Audio");
        Directory.CreateDirectory(_basePath);
    }

    public async Task<string> SaveAsync(Stream stream, string fileName, CancellationToken cancellationToken = default)
    {
        var safeName = $"{Guid.NewGuid()}_{fileName}";
        var fullPath = Path.Combine(_basePath, safeName);

        await using var fileStream = File.Create(fullPath);
        await stream.CopyToAsync(fileStream, cancellationToken);

        return fullPath;
    }
}


