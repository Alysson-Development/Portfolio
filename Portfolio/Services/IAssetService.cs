using Portfolio.Models;

namespace Portfolio.Services;

public sealed record AssetUpload(Stream Content, string FileName, string ContentType, AssetKind Kind, long Length);
public sealed record AssetDeletionResult(bool Deleted, bool IsReferenced, bool RetryScheduled, string? Error = null);

public interface IAssetService
{
    Task<Asset> UploadAsync(AssetUpload upload, CancellationToken cancellationToken = default);
    Task<Stream?> GetFontStreamAsync(int assetId, CancellationToken cancellationToken = default);
    Task<AssetDeletionResult> RequestDeletionAsync(int assetId, CancellationToken cancellationToken = default);
    Task<AssetDeletionResult> RetryPendingDeletionAsync(int assetId, CancellationToken cancellationToken = default);
}
