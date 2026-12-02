using AdUberaba.Api.Data;
using AdUberaba.Api.Dtos;
using AdUberaba.Api.Models;
using AdUberaba.Api.Services.Documents;
using Microsoft.EntityFrameworkCore;

namespace AdUberaba.Api.Services.Members;

public sealed class MemberDocumentService : IMemberDocumentService
{
    public const long MaxUploadSizeBytes = PrivateDocumentStorage.MaxUploadSizeBytes;

    private readonly AdUberabaContext _context;
    private readonly PrivateDocumentStorage _fileStorage;

    public MemberDocumentService(
        AdUberabaContext context,
        PrivateDocumentStorage fileStorage)
    {
        _context = context;
        _fileStorage = fileStorage;
    }

    public async Task<IReadOnlyList<MemberDocumentDto>> GetForMemberAsync(
        int memberId,
        CancellationToken cancellationToken)
    {
        if (!await _context.Members.AnyAsync(member => member.Id == memberId, cancellationToken))
        {
            throw new ResourceNotFoundException("Membro não encontrado.");
        }

        return await _context.MemberDocuments
            .Where(document => document.MemberId == memberId)
            .OrderBy(document => document.Kind)
            .ThenByDescending(document => document.UploadedAt)
            .Select(document => ToDto(document))
            .ToListAsync(cancellationToken);
    }

    public async Task<MemberDocumentDto> UploadAsync(
        int memberId,
        MemberDocumentKind kind,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(typeof(MemberDocumentKind), kind))
        {
            throw new PrivateDocumentValidationException("Tipo de arquivo inválido.");
        }

        if (!await _context.Members.AnyAsync(member => member.Id == memberId, cancellationToken))
        {
            throw new ResourceNotFoundException("Membro não encontrado.");
        }

        var existingPhoto = kind == MemberDocumentKind.ProfilePhoto
            ? await _context.MemberDocuments.SingleOrDefaultAsync(
                document => document.MemberId == memberId &&
                            document.Kind == MemberDocumentKind.ProfilePhoto,
                cancellationToken)
            : null;
        var previousFileName = existingPhoto?.StoredFileName;
        var document = existingPhoto ?? new MemberDocument
        {
            MemberId = memberId,
            Kind = kind
        };
        var storedFile = await _fileStorage.SaveAsync(
            "member-documents",
            memberId,
            file,
            kind == MemberDocumentKind.ProfilePhoto,
            "membro",
            cancellationToken);
        var filePath = _fileStorage.GetStoredFilePath(
            "member-documents",
            memberId,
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
                _context.MemberDocuments.Add(document);
            }

            await _context.SaveChangesAsync(cancellationToken);
            saved = true;

            if (previousFileName is not null)
            {
                _fileStorage.DeleteFile("member-documents", memberId, previousFileName);
            }

            return ToDto(document);
        }
        finally
        {
            if (!saved)
            {
                _fileStorage.TryDeleteFile(filePath, memberId, "membro");
            }
        }
    }

    public async Task<MemberDocumentContent?> GetContentAsync(
        int memberId,
        int documentId,
        CancellationToken cancellationToken)
    {
        var document = await _context.MemberDocuments
            .SingleOrDefaultAsync(
                item => item.Id == documentId && item.MemberId == memberId,
                cancellationToken);

        if (document is null)
        {
            return null;
        }

        var filePath = _fileStorage.GetStoredFilePath(
            "member-documents",
            memberId,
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

        return new MemberDocumentContent(stream, document.ContentType);
    }

    public async Task<bool> DeleteAsync(
        int memberId,
        int documentId,
        CancellationToken cancellationToken)
    {
        var document = await _context.MemberDocuments
            .SingleOrDefaultAsync(
                item => item.Id == documentId && item.MemberId == memberId,
                cancellationToken);

        if (document is null)
        {
            return false;
        }

        _context.MemberDocuments.Remove(document);
        await _context.SaveChangesAsync(cancellationToken);
        _fileStorage.DeleteFile("member-documents", memberId, document.StoredFileName);
        return true;
    }

    public Task DeleteFilesForMemberAsync(int memberId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _fileStorage.DeleteOwnerFiles("member-documents", memberId);

        return Task.CompletedTask;
    }

    private static MemberDocumentDto ToDto(MemberDocument document) =>
        new(
            document.Id,
            document.MemberId,
            document.Kind.ToString(),
            document.OriginalFileName,
            document.ContentType,
            document.FileSize,
            document.UploadedAt);
}
