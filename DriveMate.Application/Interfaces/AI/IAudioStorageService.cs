namespace DriveMate.Application.Interfaces.AI;

public interface IAudioStorageService
{
    Task<string> SaveAsync(Stream stream, string fileName, CancellationToken cancellationToken = default);
}




