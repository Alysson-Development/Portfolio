namespace Portfolio.Services;

public sealed class UnavailableStorageService(IPersistenceAvailability persistence) : IStorageService
{
    public Task<string> UploadAsync(
        Stream content,
        string fileName,
        string contentType,
        string kind,
        CancellationToken cancellationToken = default)
    {
        persistence.EnsureAvailable();
        throw new InvalidOperationException("Storage is unavailable.");
    }

    public Task DeleteAsync(string? url, CancellationToken cancellationToken = default)
    {
        persistence.EnsureAvailable();
        throw new InvalidOperationException("Storage is unavailable.");
    }

    public Task<Stream?> DownloadFontAsync(string url, CancellationToken cancellationToken = default)
    {
        persistence.EnsureAvailable();
        throw new InvalidOperationException("Storage is unavailable.");
    }
}
