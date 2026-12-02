using AdUberaba.Api.Dtos;
using AdUberaba.Api.Models;
using AdUberaba.Api.Services;
using AdUberaba.Api.Services.Documents;
using AdUberaba.Api.Services.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdUberaba.Api.Controllers;

[ApiController]
[Route("api/members")]
[Authorize(Roles = "minister,admin")]
public sealed class MembersController : ControllerBase
{
    private readonly IMemberService _members;
    private readonly IMemberDocumentService _documents;

    public MembersController(IMemberService members, IMemberDocumentService documents)
    {
        _members = members;
        _documents = documents;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MemberDto>>> GetAll(
        [FromQuery] int? congregationId,
        CancellationToken cancellationToken) =>
        Ok(await _members.GetAllAsync(congregationId, cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MemberDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var member = await _members.GetByIdAsync(id, cancellationToken);
        return member is null ? NotFound() : Ok(member);
    }

    [HttpPost]
    public async Task<ActionResult<MemberDto>> Create(
        MemberRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var member = await _members.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = member.Id }, member);
        }
        catch (ResourceNotFoundException exception)
        {
            return NotFound(new ProblemDetails { Title = exception.Message });
        }
        catch (ResourceConflictException exception)
        {
            return Conflict(new ProblemDetails { Title = exception.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MemberDto>> Update(
        int id,
        MemberRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var member = await _members.UpdateAsync(id, request, cancellationToken);
            return member is null ? NotFound() : Ok(member);
        }
        catch (ResourceNotFoundException exception)
        {
            return NotFound(new ProblemDetails { Title = exception.Message });
        }
        catch (ResourceConflictException exception)
        {
            return Conflict(new ProblemDetails { Title = exception.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _members.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }

        await _documents.DeleteFilesForMemberAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpGet("{id:int}/documents")]
    public async Task<ActionResult<IReadOnlyList<MemberDocumentDto>>> GetDocuments(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _documents.GetForMemberAsync(id, cancellationToken));
        }
        catch (ResourceNotFoundException exception)
        {
            return NotFound(new ProblemDetails { Title = exception.Message });
        }
    }

    [HttpPost("{id:int}/documents")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MemberDocumentService.MaxUploadSizeBytes + 128 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = MemberDocumentService.MaxUploadSizeBytes + 128 * 1024)]
    public async Task<ActionResult<MemberDocumentDto>> UploadDocument(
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
    }

    [HttpGet("{id:int}/documents/{documentId:int}/content")]
    public async Task<IActionResult> GetDocumentContent(
        int id,
        int documentId,
        CancellationToken cancellationToken)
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

    [HttpDelete("{id:int}/documents/{documentId:int}")]
    public async Task<IActionResult> DeleteDocument(
        int id,
        int documentId,
        CancellationToken cancellationToken)
    {
        var deleted = await _documents.DeleteAsync(id, documentId, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
