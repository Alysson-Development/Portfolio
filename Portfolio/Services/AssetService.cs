using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Services;

public sealed class AssetService(
    IDbContextFactory<PortfolioDbContext> contextFactory,
    IStorageService storage,
    IPersistenceAvailability persistence,
    ILogger<AssetService> logger) : IAssetService
{
    private const long MaxImageBytes = 5_242_880;
    private const long MaxPdfBytes = 10_485_760;
    private const long MaxFontBytes = 5_242_880;

    public async Task<Asset> UploadAsync(AssetUpload upload, CancellationToken cancellationToken = default)
    {
        persistence.EnsureAvailable();
        ArgumentNullException.ThrowIfNull(upload);
        ValidateUpload(upload);
        await ValidateSignatureAsync(upload.Content, upload.Kind, cancellationToken);

        var blobKind = upload.Kind == AssetKind.Font ? "fonts" : "assets";
        string blobUrl;
        try
        {
            var contentType = upload.Kind == AssetKind.Font ? "font/ttf" : upload.ContentType;
            blobUrl = await storage.UploadAsync(upload.Content, upload.FileName, contentType, blobKind, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Asset blob upload failed for {FileName}", upload.FileName);
            throw;
        }

        var asset = new Asset
        {
            BlobUrl = blobUrl,
            OriginalFileName = Path.GetFileName(upload.FileName),
            ContentType = upload.Kind == AssetKind.Font ? "font/ttf" : upload.ContentType,
            SizeBytes = upload.Length,
            Kind = upload.Kind,
            CreatedAt = DateTimeOffset.UtcNow
        };

        try
        {
            await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
            db.Assets.Add(asset);
            await db.SaveChangesAsync(cancellationToken);
            return asset;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Asset database save failed after blob upload {BlobUrl}; attempting compensating deletion", blobUrl);
            try { await storage.DeleteAsync(blobUrl, CancellationToken.None); }
            catch (Exception cleanupEx)
            {
                logger.LogError(cleanupEx, "Could not clean orphaned blob {BlobUrl}; recording it for retry", blobUrl);
                try
                {
                    await using var retryDb = await contextFactory.CreateDbContextAsync(CancellationToken.None);
                    retryDb.Assets.Add(new Asset
                    {
                        BlobUrl = blobUrl,
                        OriginalFileName = Path.GetFileName(upload.FileName),
                        ContentType = upload.Kind == AssetKind.Font ? "font/ttf" : upload.ContentType,
                        SizeBytes = upload.Length,
                        Kind = upload.Kind,
                        DeletionStatus = AssetDeletionStatus.DeleteFailed,
                        DeleteAttempts = 1,
                        DeleteRequestedAt = DateTimeOffset.UtcNow,
                        LastDeleteError = cleanupEx.Message[..Math.Min(cleanupEx.Message.Length, 2000)],
                        CreatedAt = DateTimeOffset.UtcNow
                    });
                    await retryDb.SaveChangesAsync(CancellationToken.None);
                }
                catch (Exception trackingEx)
                {
                    logger.LogCritical(trackingEx, "Could not persist a retry record for orphaned blob {BlobUrl}", blobUrl);
                }
            }
            throw;
        }
    }

    public async Task<Stream?> GetFontStreamAsync(int assetId, CancellationToken cancellationToken = default)
    {
        persistence.EnsureAvailable();
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var asset = await db.Assets.AsNoTracking().SingleOrDefaultAsync(
            x => x.Id == assetId && x.Kind == AssetKind.Font && x.DeletionStatus == AssetDeletionStatus.Active,
            cancellationToken);
        if (asset is null
            || asset.SizeBytes > MaxFontBytes
            || !asset.OriginalFileName.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase))
            return null;

        return await storage.DownloadFontAsync(asset.BlobUrl, cancellationToken);
    }

    public async Task<AssetDeletionResult> RequestDeletionAsync(int assetId, CancellationToken cancellationToken = default)
    {
        persistence.EnsureAvailable();
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var asset = await db.Assets.SingleOrDefaultAsync(x => x.Id == assetId, cancellationToken);
        if (asset is null) return new AssetDeletionResult(true, false, false);
        if (await IsReferencedAsync(db, asset, cancellationToken)) return new AssetDeletionResult(false, true, false);

        asset.DeletionStatus = AssetDeletionStatus.PendingDeletion;
        asset.DeleteRequestedAt = DateTimeOffset.UtcNow;
        asset.LastDeleteError = null;
        await db.SaveChangesAsync(cancellationToken); // database state is durable before touching Blob Storage
        return await DeletePendingAsync(assetId, cancellationToken);
    }

    public Task<AssetDeletionResult> RetryPendingDeletionAsync(int assetId, CancellationToken cancellationToken = default)
        => DeletePendingAsync(assetId, cancellationToken);

    private async Task<AssetDeletionResult> DeletePendingAsync(int assetId, CancellationToken cancellationToken)
    {
        persistence.EnsureAvailable();
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var asset = await db.Assets.SingleOrDefaultAsync(x => x.Id == assetId, cancellationToken);
        if (asset is null) return new AssetDeletionResult(true, false, false);
        if (await IsReferencedAsync(db, asset, cancellationToken))
        {
            asset.DeletionStatus = AssetDeletionStatus.Active;
            asset.DeleteRequestedAt = null;
            await db.SaveChangesAsync(cancellationToken);
            return new AssetDeletionResult(false, true, false);
        }

        try
        {
            await storage.DeleteAsync(asset.BlobUrl, cancellationToken);
            db.Assets.Remove(asset);
            await db.SaveChangesAsync(cancellationToken);
            return new AssetDeletionResult(true, false, false);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Blob deletion failed for asset {AssetId}", assetId);
            asset.DeletionStatus = AssetDeletionStatus.DeleteFailed;
            asset.DeleteAttempts++;
            asset.LastDeleteError = ex.Message[..Math.Min(ex.Message.Length, 2000)];
            await db.SaveChangesAsync(cancellationToken);
            return new AssetDeletionResult(false, false, true, "Blob deletion failed and was queued for retry.");
        }
    }

    private static async Task<bool> IsReferencedAsync(PortfolioDbContext db, Asset asset, CancellationToken cancellationToken)
    {
        var assetId = asset.Id;
        var blobUrl = asset.BlobUrl;
        return await db.SiteSettings.AnyAsync(x => x.LogoAssetId == assetId
                                                     || x.ProfileImageAssetId == assetId
                                                     || x.ResumeAssetId == assetId
                                                     || x.ProfileImage == blobUrl
                                                     || x.CvUrl == blobUrl, cancellationToken)
               || await db.About.AnyAsync(x => x.Image == blobUrl, cancellationToken)
               || await db.EducationItems.AnyAsync(x => x.Image == blobUrl, cancellationToken)
               || await db.Projects.AnyAsync(x => x.Image == blobUrl, cancellationToken)
               || await db.Technologies.AnyAsync(x => x.IconAssetId == assetId || x.Icon == blobUrl, cancellationToken)
               || await db.FontSettings.AnyAsync(x => x.HeadingFontAssetId == assetId || x.DescriptionFontAssetId == assetId, cancellationToken)
               || await db.AboutSettings.AnyAsync(x => x.ProfileAssetId == assetId, cancellationToken)
               || await db.Languages.AnyAsync(x => x.CertificateAssetId == assetId, cancellationToken)
               || await db.ProjectMedia.AnyAsync(x => x.AssetId == assetId, cancellationToken)
               || await db.ExperienceMedia.AnyAsync(x => x.AssetId == assetId, cancellationToken);
    }

    private static void ValidateUpload(AssetUpload upload)
    {
        if (upload.Length < 1)
            throw new InvalidOperationException(upload.Kind == AssetKind.Font
                ? "The TTF font file is empty."
                : "The file is empty.");
        var extension = Path.GetExtension(upload.FileName).ToLowerInvariant();
        var validContentType = upload.Kind switch
        {
            AssetKind.Image when extension is ".png" => upload.ContentType.Equals("image/png", StringComparison.OrdinalIgnoreCase),
            AssetKind.Image when extension is ".jpg" or ".jpeg" => upload.ContentType.Equals("image/jpeg", StringComparison.OrdinalIgnoreCase),
            AssetKind.Image when extension is ".webp" => upload.ContentType.Equals("image/webp", StringComparison.OrdinalIgnoreCase),
            AssetKind.Document when extension is ".pdf" => upload.ContentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase),
            AssetKind.Font when extension is ".ttf" => upload.ContentType.Equals("font/ttf", StringComparison.OrdinalIgnoreCase)
                                                        || upload.ContentType.Equals("application/x-font-ttf", StringComparison.OrdinalIgnoreCase)
                                                        || upload.ContentType.Equals("application/octet-stream", StringComparison.OrdinalIgnoreCase),
            _ => false
        };
        var max = upload.Kind switch { AssetKind.Image => MaxImageBytes, AssetKind.Document => MaxPdfBytes, _ => MaxFontBytes };
        if (upload.Length > max)
            throw new InvalidOperationException(upload.Kind == AssetKind.Font
                ? "TTF font files must not exceed 5 MB."
                : "The file exceeds the maximum allowed size.");
        if (!validContentType)
            throw new InvalidOperationException(upload.Kind == AssetKind.Font
                ? "Only TTF font files with a supported TTF Content-Type are allowed."
                : "The supplied Content-Type does not match an allowed format.");
    }

    private static async Task ValidateSignatureAsync(Stream content, AssetKind kind, CancellationToken cancellationToken)
    {
        if (!content.CanSeek)
            throw new InvalidOperationException(kind == AssetKind.Font
                ? "The TTF font stream cannot be validated."
                : "The file stream must support validation.");
        var buffer = new byte[12];
        var read = 0;
        while (read < buffer.Length)
        {
            var count = await content.ReadAsync(buffer.AsMemory(read), cancellationToken);
            if (count == 0)
                break;
            read += count;
        }
        content.Position = 0;
        var valid = kind switch
        {
            AssetKind.Document => read >= 4 && buffer[..4].SequenceEqual("%PDF"u8.ToArray()),
            AssetKind.Font => read >= 4
                              && (buffer[..4].SequenceEqual(new byte[] { 0, 1, 0, 0 })
                                  || buffer[..4].SequenceEqual("true"u8.ToArray())),
            AssetKind.Image => (read >= 8 && buffer[..8].SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }))
                               || (read >= 4 && buffer[0] == 255 && buffer[1] == 216 && buffer[2] == 255)
                               || (read >= 12 && buffer[..4].SequenceEqual("RIFF"u8.ToArray()) && buffer[8..12].SequenceEqual("WEBP"u8.ToArray())),
            _ => false
        };
        if (!valid)
            throw new InvalidOperationException(kind == AssetKind.Font
                ? "The file does not contain a valid TrueType font."
                : "The file content does not match the declared format.");
    }
}
