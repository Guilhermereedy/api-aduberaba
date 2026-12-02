namespace AdUberaba.Api.Dtos;

public sealed record MinisterDocumentDto(
    int Id,
    int UserId,
    string Kind,
    string OriginalFileName,
    string ContentType,
    long FileSize,
    DateTime UploadedAt);
