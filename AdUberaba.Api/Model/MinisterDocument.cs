namespace AdUberaba.Api.Models;

public sealed class MinisterDocument
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public MemberDocumentKind Kind { get; set; }
    public string OriginalFileName { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public Aduberaba.Data.Entities.User User { get; set; } = null!;
}

public sealed record MinisterDocumentContent(Stream Stream, string ContentType);
