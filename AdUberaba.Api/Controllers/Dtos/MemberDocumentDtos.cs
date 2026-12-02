namespace AdUberaba.Api.Dtos;

public sealed record MemberDocumentDto(
    int Id,
    int MemberId,
    string Kind,
    string OriginalFileName,
    string ContentType,
    long FileSize,
    DateTime UploadedAt);
