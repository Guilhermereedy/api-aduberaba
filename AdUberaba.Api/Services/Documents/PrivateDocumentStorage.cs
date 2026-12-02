using System.Globalization;
using System.Text;
using AdUberaba.Api.Models;

namespace AdUberaba.Api.Services.Documents;

public sealed class PrivateDocumentStorage
{
    public const long MaxUploadSizeBytes = 10 * 1024 * 1024;
    private const int MaxOriginalFileNameLength = 255;

    private static readonly IReadOnlyDictionary<string, string> AllowedContentTypes =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".png"] = "image/png",
            [".gif"] = "image/gif",
            [".webp"] = "image/webp",
            [".pdf"] = "application/pdf"
        };

    private readonly string _appDataDirectory;
    private readonly ILogger<PrivateDocumentStorage> _logger;

    public PrivateDocumentStorage(
        IWebHostEnvironment environment,
        ILogger<PrivateDocumentStorage> logger)
    {
        _appDataDirectory = Path.GetFullPath(
            Path.Combine(environment.ContentRootPath, "App_Data"));
        _logger = logger;
    }

    public async Task<StoredPrivateDocument> SaveAsync(
        string storageFolder,
        int ownerId,
        IFormFile file,
        bool isProfilePhoto,
        string ownerLabel,
        CancellationToken cancellationToken)
    {
        if (file.Length <= 0 || file.Length > MaxUploadSizeBytes)
        {
            throw new PrivateDocumentValidationException("O arquivo deve ter entre 1 byte e 10 MB.");
        }

        var originalFileName = GetSafeOriginalFileName(file.FileName);
        var extension = Path.GetExtension(originalFileName);
        if (!AllowedContentTypes.TryGetValue(extension, out var contentType))
        {
            throw new PrivateDocumentValidationException("São aceitos arquivos JPG, PNG, GIF, WEBP ou PDF.");
        }

        if (isProfilePhoto && string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            throw new PrivateDocumentValidationException($"A foto do {ownerLabel} deve ser uma imagem.");
        }

        if (!await HasValidSignatureAsync(file, extension, cancellationToken))
        {
            throw new PrivateDocumentValidationException("O conteúdo do arquivo não corresponde ao formato informado.");
        }

        Directory.CreateDirectory(GetOwnerDirectory(storageFolder, ownerId));
        var storedFileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var filePath = GetStoredFilePath(storageFolder, ownerId, storedFileName);
        var saved = false;

        try
        {
            await using (var source = file.OpenReadStream())
            await using (var destination = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                81920,
                FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                await source.CopyToAsync(destination, cancellationToken);
            }

            saved = true;
            return new StoredPrivateDocument(
                originalFileName,
                storedFileName,
                contentType,
                file.Length);
        }
        finally
        {
            if (!saved)
            {
                TryDeleteFile(filePath, ownerId, ownerLabel);
            }
        }
    }

    public string GetStoredFilePath(string storageFolder, int ownerId, string storedFileName)
    {
        if (string.IsNullOrWhiteSpace(storedFileName) ||
            !string.Equals(Path.GetFileName(storedFileName), storedFileName, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Nome de arquivo armazenado inválido.");
        }

        return Path.Combine(GetOwnerDirectory(storageFolder, ownerId), storedFileName);
    }

    public void DeleteOwnerFiles(string storageFolder, int ownerId)
    {
        var directory = GetOwnerDirectory(storageFolder, ownerId);
        if (Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    public void DeleteFile(string storageFolder, int ownerId, string storedFileName) =>
        File.Delete(GetStoredFilePath(storageFolder, ownerId, storedFileName));

    public void TryDeleteFile(string filePath, int ownerId, string ownerLabel)
    {
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
        catch (IOException exception)
        {
            _logger.LogError(exception, "Não foi possível remover arquivo temporário de {OwnerLabel} {OwnerId}.", ownerLabel, ownerId);
        }
        catch (UnauthorizedAccessException exception)
        {
            _logger.LogError(exception, "Não foi possível remover arquivo temporário de {OwnerLabel} {OwnerId}.", ownerLabel, ownerId);
        }
    }

    private string GetOwnerDirectory(string storageFolder, int ownerId)
    {
        if (ownerId <= 0 ||
            string.IsNullOrWhiteSpace(storageFolder) ||
            !string.Equals(Path.GetFileName(storageFolder), storageFolder, StringComparison.Ordinal))
        {
            throw new ArgumentOutOfRangeException(nameof(ownerId));
        }

        return Path.Combine(
            _appDataDirectory,
            storageFolder,
            ownerId.ToString(CultureInfo.InvariantCulture));
    }

    private static string GetSafeOriginalFileName(string fileName)
    {
        var normalizedName = fileName.Replace('\\', '/');
        var baseName = normalizedName[(normalizedName.LastIndexOf('/') + 1)..];
        var safeName = new string(baseName.Where(character => !char.IsControl(character)).ToArray()).Trim();

        if (safeName.Length == 0)
        {
            throw new PrivateDocumentValidationException("O nome do arquivo é inválido.");
        }

        return safeName.Length <= MaxOriginalFileNameLength
            ? safeName
            : safeName[^MaxOriginalFileNameLength..];
    }

    private static async Task<bool> HasValidSignatureAsync(
        IFormFile file,
        string extension,
        CancellationToken cancellationToken)
    {
        var header = new byte[12];
        await using var stream = file.OpenReadStream();
        var bytesRead = 0;
        while (bytesRead < header.Length)
        {
            var read = await stream.ReadAsync(header.AsMemory(bytesRead), cancellationToken);
            if (read == 0)
            {
                break;
            }

            bytesRead += read;
        }

        return extension.ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" =>
                bytesRead >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" =>
                bytesRead >= 8 &&
                header.AsSpan(0, 8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
            ".gif" =>
                bytesRead >= 6 &&
                (Encoding.ASCII.GetString(header, 0, 6) == "GIF87a" ||
                 Encoding.ASCII.GetString(header, 0, 6) == "GIF89a"),
            ".webp" =>
                bytesRead >= 12 &&
                Encoding.ASCII.GetString(header, 0, 4) == "RIFF" &&
                Encoding.ASCII.GetString(header, 8, 4) == "WEBP",
            ".pdf" =>
                bytesRead >= 5 && Encoding.ASCII.GetString(header, 0, 5) == "%PDF-",
            _ => false
        };
    }
}

public sealed record StoredPrivateDocument(
    string OriginalFileName,
    string StoredFileName,
    string ContentType,
    long FileSize);

public sealed class PrivateDocumentValidationException : Exception
{
    public PrivateDocumentValidationException(string message) : base(message) { }
}
