
using Azure;
using Azure.Identity;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace Portfolio.Services;

public sealed class AzureBlobStorageService : IStorageService
{
    private readonly BlobContainerClient _container;

    public AzureBlobStorageService(IConfiguration configuration)
        => _container = CreateContainerClient(configuration);

    public static void ValidateConfiguration(IConfiguration configuration)
        => _ = GetStorageLocation(configuration);

    private static BlobContainerClient CreateContainerClient(IConfiguration configuration)
    {
        var (serviceUri, containerName) = GetStorageLocation(configuration);
        var serviceClient = new BlobServiceClient(
            serviceUri,
            new DefaultAzureCredential());

        return serviceClient.GetBlobContainerClient(containerName);
    }

    private static (Uri ServiceUri, string ContainerName) GetStorageLocation(
        IConfiguration configuration)
    {
        var serviceUriValue = configuration["Blob:ServiceUri"];
        if (string.IsNullOrWhiteSpace(serviceUriValue))
            throw new InvalidOperationException("Blob:ServiceUri is not configured.");

        if (!Uri.TryCreate(serviceUriValue, UriKind.Absolute, out var serviceUri)
            || serviceUri.Scheme != Uri.UriSchemeHttps
            || string.IsNullOrWhiteSpace(serviceUri.Host)
            || !string.IsNullOrEmpty(serviceUri.UserInfo)
            || !string.IsNullOrEmpty(serviceUri.Query)
            || !string.IsNullOrEmpty(serviceUri.Fragment))
            throw new InvalidOperationException(
                "Blob:ServiceUri must be a valid HTTPS URL without credentials, a query, or a fragment.");

        var containerName = configuration["Blob:Container"];
        if (string.IsNullOrWhiteSpace(containerName))
            throw new InvalidOperationException("Blob:Container is not configured.");

        if (!IsValidContainerName(containerName))
            throw new InvalidOperationException(
                "Blob:Container must be a valid Azure container name.");

        return (serviceUri, containerName);
    }

    private static bool IsValidContainerName(string? name)
    {
        if (name is null || name.Length is < 3 or > 63
            || !IsLowercaseLetterOrDigit(name[0])
            || !IsLowercaseLetterOrDigit(name[^1])
            || name.Contains("--", StringComparison.Ordinal))
            return false;

        return name.All(character =>
            IsLowercaseLetterOrDigit(character) || character == '-');
    }

    private static bool IsLowercaseLetterOrDigit(char character)
        => character is >= 'a' and <= 'z'
            || character is >= '0' and <= '9';

    public async Task<string> UploadAsync(
        Stream content,
        string fileName,
        string contentType,
        string kind,
        CancellationToken cancellationToken = default)
    {
        if (kind is not ("assets" or "fonts"))
            throw new ArgumentException("Invalid file type.", nameof(kind));

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var objectName = $"{kind}/{Guid.NewGuid():N}{extension}";
        var blob = _container.GetBlobClient(objectName);

        await blob.UploadAsync(
            content,
            new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = contentType
                }
            },
            cancellationToken);

        return blob.Uri.ToString();
    }

    public async Task DeleteAsync(
        string? url,
        CancellationToken cancellationToken = default)
    {
        var objectName = GetBlobName(url);

        await _container
            .GetBlobClient(objectName)
            .DeleteIfExistsAsync(
                cancellationToken: cancellationToken);
    }

    public async Task<Stream?> DownloadFontAsync(
        string url,
        CancellationToken cancellationToken = default)
    {
        var objectName = GetBlobName(url);
        if (!objectName.StartsWith("fonts/", StringComparison.Ordinal))
            throw new InvalidOperationException("The requested asset is not a font.");

        try
        {
            var response = await _container.GetBlobClient(objectName).DownloadContentAsync(cancellationToken);
            return new MemoryStream(response.Value.Content.ToArray(), writable: false);
        }
        catch (RequestFailedException exception) when (exception.Status == 404)
        {
            return null;
        }
    }

    private string GetBlobName(string? url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || uri.Scheme != Uri.UriSchemeHttps
            || !string.IsNullOrEmpty(uri.UserInfo)
            || !string.IsNullOrEmpty(uri.Query)
            || !string.IsNullOrEmpty(uri.Fragment)
            || !string.Equals(uri.Host, _container.Uri.Host, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                "The asset URL does not belong to the configured storage.");

        var prefix = _container.Uri.AbsolutePath.TrimEnd('/') + "/";
        if (!uri.AbsolutePath.StartsWith(prefix, StringComparison.Ordinal))
            throw new InvalidOperationException(
                "The asset URL does not belong to the configured container.");

        var objectName = Uri.UnescapeDataString(uri.AbsolutePath[prefix.Length..]);
        if (string.IsNullOrWhiteSpace(objectName))
            throw new InvalidOperationException("The asset URL does not contain a blob name.");

        return objectName;
    }
}
