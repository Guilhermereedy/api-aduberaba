using AdUberaba.Api.Dtos;
using AdUberaba.Api.Models;

namespace AdUberaba.Api.Services.Ministers;

public interface IMinisterDocumentService
{
    Task<IReadOnlyList<MinisterDocumentDto>> GetForMinisterAsync(
        int ministerId,
        CancellationToken cancellationToken);

    Task<MinisterDocumentDto> UploadAsync(
        int ministerId,
        MemberDocumentKind kind,
        IFormFile file,
        CancellationToken cancellationToken);

    Task<MinisterDocumentContent?> GetContentAsync(
        int ministerId,
        int documentId,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(
        int ministerId,
        int documentId,
        CancellationToken cancellationToken);
}
