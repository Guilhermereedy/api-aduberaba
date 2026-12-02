namespace AdUberaba.Api.Models;

public enum MemberDocumentKind
{
    ProfilePhoto = 1,
    Attachment = 2
}

public sealed class MemberDocument
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public MemberDocumentKind Kind { get; set; }
    public string OriginalFileName { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public Member Member { get; set; } = null!;
}
