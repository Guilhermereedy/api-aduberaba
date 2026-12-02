using AdUberaba.Api.Dtos;
using AdUberaba.Api.Logging;
using AdUberaba.Api.Models;
using AdUberaba.Api.Services;
using AdUberaba.Api.Services.Auth;
using AdUberaba.Api.Services.Documents;
using AdUberaba.Api.Services.Ministers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdUberaba.Api.Controllers;

[ApiController]
[Route("api/ministers")]
[Authorize(Roles = "admin")]
public sealed class MinistersController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IMinisterDocumentService _documents;
    private readonly ILogger<MinistersController> _logger;
    private readonly LoggingEvents loggingEvents = new();

    public MinistersController(
        IAuthService authService,
        IMinisterDocumentService documents,
        ILogger<MinistersController> logger)
    {
        _authService = authService;
        _documents = documents;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<ResponseModel>> Create(
        CreateMinisterRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var minister = await _authService.CreateMinisterAsync(request, cancellationToken);
            return minister is null
                ? Conflict(ResponseModel.Warning("O usuário ou e-mail informado já está cadastrado."))
                : StatusCode(
                    StatusCodes.Status201Created,
                    ResponseModel.Complete(
                        "Ministro cadastrado. A senha provisória foi enviada ao e-mail informado.",
                        minister));
        }
        catch (Exception exception)
        {
            loggingEvents.HandleLog(_logger, exception, null, typeof(MinistersController).Namespace!);
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                ResponseModel.Fail(
                    "Não foi possível cadastrar o ministro ou enviar o acesso inicial.",
                    error: "MINISTER_CREATE_FAILED"));
        }
    }

    [HttpGet("{id:int}/documents")]
    public async Task<ActionResult<IReadOnlyList<MinisterDocumentDto>>> GetDocuments(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _documents.GetForMinisterAsync(id, cancellationToken));
        }
        catch (ResourceNotFoundException exception)
        {
            return NotFound(new ProblemDetails { Title = exception.Message });
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return HandleDocumentFailure(exception, new { ministerId = id, operation = "list-documents" });
        }
    }

    [HttpPost("{id:int}/documents")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MinisterDocumentService.MaxUploadSizeBytes + 128 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = MinisterDocumentService.MaxUploadSizeBytes + 128 * 1024)]
    public async Task<ActionResult<MinisterDocumentDto>> UploadDocument(
        int id,
        [FromForm] MemberDocumentKind kind,
        [FromForm] IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return BadRequest(new ProblemDetails { Title = "Selecione um arquivo para enviar." });
        }

        try
        {
            return Ok(await _documents.UploadAsync(id, kind, file, cancellationToken));
        }
        catch (ResourceNotFoundException exception)
        {
            return NotFound(new ProblemDetails { Title = exception.Message });
        }
        catch (PrivateDocumentValidationException exception)
        {
            return BadRequest(new ProblemDetails { Title = exception.Message });
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return HandleDocumentFailure(
                exception,
                new { ministerId = id, kind, fileName = file.FileName });
        }
    }

    [HttpGet("{id:int}/documents/{documentId:int}/content")]
    public async Task<IActionResult> GetDocumentContent(
        int id,
        int documentId,
        CancellationToken cancellationToken)
    {
        try
        {
            var content = await _documents.GetContentAsync(id, documentId, cancellationToken);
            if (content is null)
            {
                return NotFound();
            }

            Response.Headers.CacheControl = "private, no-store";
            Response.Headers["X-Content-Type-Options"] = "nosniff";
            return File(content.Stream, content.ContentType);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return HandleDocumentFailure(
                exception,
                new { ministerId = id, documentId, operation = "read-document" });
        }
    }

    [HttpDelete("{id:int}/documents/{documentId:int}")]
    public async Task<IActionResult> DeleteDocument(
        int id,
        int documentId,
        CancellationToken cancellationToken)
    {
        try
        {
            var deleted = await _documents.DeleteAsync(id, documentId, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return HandleDocumentFailure(
                exception,
                new { ministerId = id, documentId, operation = "delete-document" });
        }
    }

    private ObjectResult HandleDocumentFailure(Exception exception, object inputData)
    {
        loggingEvents.HandleLog(_logger, exception, inputData, typeof(MinistersController).Namespace!);
        return StatusCode(
            StatusCodes.Status500InternalServerError,
            ResponseModel.Fail(
                "Não foi possível processar os arquivos do ministro.",
                error: "MINISTER_DOCUMENT_FAILED"));
    }
}
