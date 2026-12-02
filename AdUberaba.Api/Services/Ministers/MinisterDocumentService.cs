using AdUberaba.Api.Data;
using AdUberaba.Api.Dtos;
using AdUberaba.Api.Models;
using AdUberaba.Api.Services.Documents;
using Microsoft.EntityFrameworkCore;

namespace AdUberaba.Api.Services.Ministers;

public sealed class MinisterDocumentService : IMinisterDocumentService
{
    public const long MaxUploadSizeBytes = PrivateDocumentStorage.MaxUploadSizeBytes;

    private readonly AdUberabaContext _context;
    private readonly PrivateDocumentStorage _fileStorage;

    public MinisterDocumentService(
        AdUberabaContext context,
        PrivateDocumentStorage fileStorage)
    {
        _context = context;
        _fileStorage = fileStorage;
    }

    public async Task<IReadOnlyList<MinisterDocumentDto>> GetForMinisterAsync(
        int ministerId,
        CancellationToken cancellationToken)
    {
        await EnsureMinisterExistsAsync(ministerId, cancellationToken);
        return await _context.MinisterDocuments
            .Where(document => document.UserId == ministerId)
            .OrderBy(document => document.Kind)
            .ThenByDescending(document => document.UploadedAt)
            .Select(document => ToDto(document))
            .ToListAsync(cancellationToken);
    }

    public async Task<MinisterDocumentDto> UploadAsync(
        int ministerId,
        MemberDocumentKind kind,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(typeof(MemberDocumentKind), kind))
        {
            throw new PrivateDocumentValidationException("Tipo de arquivo inválido.");
        }

        await EnsureMinisterExistsAsync(ministerId, cancellationToken);
        var existingPhoto = kind == MemberDocumentKind.ProfilePhoto
            ? await _context.MinisterDocuments.SingleOrDefaultAsync(
                document => document.UserId == ministerId &&
                            document.Kind == MemberDocumentKind.ProfilePhoto,
                cancellationToken)
            : null;
        var previousFileName = existingPhoto?.StoredFileName;
        var document = existingPhoto ?? new MinisterDocument
        {
            UserId = ministerId,
            Kind = kind
        };
        var storedFile = await _fileStorage.SaveAsync(
            "minister-documents",
            ministerId,
            file,
            kind == MemberDocumentKind.ProfilePhoto,
            "ministro",
            cancellationToken);
        var filePath = _fileStorage.GetStoredFilePath(
            "minister-documents",
            ministerId,
            storedFile.StoredFileName);
        var saved = false;

        try
        {
            document.OriginalFileName = storedFile.OriginalFileName;
            document.StoredFileName = storedFile.StoredFileName;
            document.ContentType = storedFile.ContentType;
            document.FileSize = storedFile.FileSize;
            document.UploadedAt = DateTime.UtcNow;

            if (existingPhoto is null)
            {
                _context.MinisterDocuments.Add(document);
            }

            await _context.SaveChangesAsync(cancellationToken);
            saved = true;

            if (previousFileName is not null)
            {
                _fileStorage.DeleteFile("minister-documents", ministerId, previousFileName);
            }

            return ToDto(document);
        }
        finally
        {
            if (!saved)
            {
                _fileStorage.TryDeleteFile(filePath, ministerId, "ministro");
            }
        }
    }

    public async Task<MinisterDocumentContent?> GetContentAsync(
        int ministerId,
        int documentId,
        CancellationToken cancellationToken)
    {
        var document = await _context.MinisterDocuments.SingleOrDefaultAsync(
            item => item.Id == documentId && item.UserId == ministerId,
            cancellationToken);
        if (document is null)
        {
            return null;
        }

        var filePath = _fileStorage.GetStoredFilePath(
            "minister-documents",
            ministerId,
            document.StoredFileName);
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("O arquivo cadastrado não foi encontrado no armazenamento local.");
        }

        var stream = new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            81920,
            FileOptions.Asynchronous | FileOptions.SequentialScan);
        return new MinisterDocumentContent(stream, document.ContentType);
    }

    public async Task<bool> DeleteAsync(
        int ministerId,
        int documentId,
        CancellationToken cancellationToken)
    {
        var document = await _context.MinisterDocuments.SingleOrDefaultAsync(
            item => item.Id == documentId && item.UserId == ministerId,
            cancellationToken);
        if (document is null)
        {
            return false;
        }

        _context.MinisterDocuments.Remove(document);
        await _context.SaveChangesAsync(cancellationToken);
        _fileStorage.DeleteFile("minister-documents", ministerId, document.StoredFileName);
        return true;
    }

    private async Task EnsureMinisterExistsAsync(int ministerId, CancellationToken cancellationToken)
    {
        if (ministerId <= 0 ||
            !await _context.Users.AnyAsync(
                user => user.Id == ministerId && user.Role == "minister",
                cancellationToken))
        {
            throw new ResourceNotFoundException("Ministro não encontrado.");
        }
    }

    private static MinisterDocumentDto ToDto(MinisterDocument document) =>
        new(
            document.Id,
            document.UserId,
            document.Kind.ToString(),
            document.OriginalFileName,
            document.ContentType,
            document.FileSize,
            document.UploadedAt);
}
