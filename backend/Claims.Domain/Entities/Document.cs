
namespace Claims.Domain.Entities;
public class Document
{
    public int DocumentId { get; set; }

    public int ClaimId { get; set; }

    // Original file name shown to the user
    public string FileName { get; set; } = string.Empty;

    // Unique, generated file name used for storage
    public string StoredFileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    public string StoragePath { get; set; } = string.Empty;

    public int UploadedByAdjusterId { get; set; }

    public DateTime UploadedAt { get; set; }

    public Claim Claim { get; set; } = null!;

    public Adjuster UploadedByAdjuster { get; set; } = null!;
}