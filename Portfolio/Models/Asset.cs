namespace Portfolio.Models;

public enum AssetKind { Image, Document, Font }
public enum AssetDeletionStatus { Active, PendingDeletion, DeleteFailed }

public class Asset
{
    public int Id { get; set; }
    public string BlobUrl { get; set; } = "";
    public string OriginalFileName { get; set; } = "";
    public string ContentType { get; set; } = "";
    public long SizeBytes { get; set; }
    public AssetKind Kind { get; set; }
    public AssetDeletionStatus DeletionStatus { get; set; } = AssetDeletionStatus.Active;
    public int DeleteAttempts { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? DeleteRequestedAt { get; set; }
    public string? LastDeleteError { get; set; }
}
