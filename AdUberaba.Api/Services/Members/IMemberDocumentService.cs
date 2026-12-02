using AdUberaba.Api.Dtos;
using AdUberaba.Api.Models;
using Microsoft.AspNetCore.Http;

namespace AdUberaba.Api.Services.Members;

public interface IMemberDocumentService
{
    Task<IReadOnlyList<MemberDocumentDto>> GetForMemberAsync(
        int memberId,
        CancellationToken cancellationToken);

    Task<MemberDocumentDto> UploadAsync(
        int memberId,
        MemberDocumentKind kind,
        IFormFile file,
        CancellationToken cancellationToken);

    Task<MemberDocumentContent?> GetContentAsync(
        int memberId,
        int documentId,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(
        int memberId,
        int documentId,
        CancellationToken cancellationToken);

    Task DeleteFilesForMemberAsync(int memberId, CancellationToken cancellationToken);
}

public sealed record MemberDocumentContent(Stream Stream, string ContentType);
