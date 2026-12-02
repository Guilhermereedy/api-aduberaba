using AdUberaba.Api.Dtos;
using AdUberaba.Api.Logging;
using AdUberaba.Api.Models;
using AdUberaba.Api.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;

namespace AdUberaba.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;
    private readonly IMemoryCache _memoryCache;
    private readonly LoggingEvents loggingEvents = new();

    public AuthController(
        IAuthService authService,
        ILogger<AuthController> logger,
        IMemoryCache memoryCache)
    {
        _authService = authService;
        _logger = logger;
        _memoryCache = memoryCache;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(ResponseModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ResponseModel>> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _authService.LoginAsync(request, cancellationToken);
            return response is null
                ? Unauthorized(ResponseModel.Fail("Usuário ou senha inválidos.", error: "AUTH_INVALID_CREDENTIALS"))
                : Ok(ResponseModel.Complete(data: response));
        }
        catch (Exception exception)
        {
            loggingEvents.HandleLog(_logger, exception, null, typeof(AuthController).Namespace!);
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                ResponseModel.Fail("Não foi possível realizar o login.", error: "AUTH_LOGIN_FAILED"));
        }
    }

    [AllowAnonymous]
    [HttpPost("first-access")]
    public async Task<ActionResult<ResponseModel>> RequestFirstAccess(
        FirstAccessRequest request,
        CancellationToken cancellationToken)
    {
        var cacheKey = $"minister-first-access:{request.Email.Trim().ToUpperInvariant()}";
        if (_memoryCache.TryGetValue(cacheKey, out _))
        {
            return Ok(ResponseModel.Complete(
                "Se o e-mail estiver associado a um ministro ativo, enviaremos uma senha provisória."));
        }

        _memoryCache.Set(cacheKey, true, TimeSpan.FromMinutes(1));

        try
        {
            await _authService.RequestFirstAccessAsync(request, cancellationToken);
            return Ok(ResponseModel.Complete(
                "Se o e-mail estiver associado a um ministro ativo, enviaremos uma senha provisória."));
        }
        catch (Exception exception)
        {
            _memoryCache.Remove(cacheKey);
            loggingEvents.HandleLog(_logger, exception, null, typeof(AuthController).Namespace!);
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                ResponseModel.Fail(
                    "Não foi possível enviar a senha provisória. Tente novamente mais tarde.",
                    error: "AUTH_FIRST_ACCESS_FAILED"));
        }
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<ActionResult<ResponseModel>> ChangePassword(
        ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized(ResponseModel.Fail("Sessão inválida.", error: "AUTH_INVALID_SESSION"));
        }

        try
        {
            var response = await _authService.ChangePasswordAsync(
                userId.Value,
                request,
                cancellationToken);
            return response is null
                ? BadRequest(ResponseModel.Warning(
                    "A senha atual está incorreta ou a senha provisória expirou. Solicite uma nova senha."))
                : Ok(ResponseModel.Complete("Senha alterada com sucesso.", response));
        }
        catch (Exception exception)
        {
            loggingEvents.HandleLog(_logger, exception, null, typeof(AuthController).Namespace!);
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                ResponseModel.Fail("Não foi possível alterar a senha.", error: "AUTH_CHANGE_PASSWORD_FAILED"));
        }
    }

    [Authorize(Roles = "minister,admin")]
    [HttpGet("profile")]
    public async Task<ActionResult<ResponseModel>> GetProfile(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized(ResponseModel.Fail("Sessão inválida.", error: "AUTH_INVALID_SESSION"));
        }

        try
        {
            var profile = await _authService.GetProfileAsync(userId.Value, cancellationToken);
            return profile is null
                ? NotFound(ResponseModel.Info("Perfil não encontrado."))
                : Ok(ResponseModel.Complete(data: profile));
        }
        catch (Exception exception)
        {
            loggingEvents.HandleLog(_logger, exception, null, typeof(AuthController).Namespace!);
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                ResponseModel.Fail("Não foi possível carregar o perfil.", error: "AUTH_PROFILE_READ_FAILED"));
        }
    }

    [Authorize(Roles = "minister,admin")]
    [HttpPut("profile")]
    public async Task<ActionResult<ResponseModel>> UpdateProfile(
        UpdateProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized(ResponseModel.Fail("Sessão inválida.", error: "AUTH_INVALID_SESSION"));
        }

        try
        {
            var profile = await _authService.UpdateProfileAsync(
                userId.Value,
                request,
                cancellationToken);
            return profile is null
                ? NotFound(ResponseModel.Info("Perfil não encontrado."))
                : Ok(ResponseModel.Complete("Perfil atualizado com sucesso.", profile));
        }
        catch (Exception exception)
        {
            loggingEvents.HandleLog(_logger, exception, null, typeof(AuthController).Namespace!);
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                ResponseModel.Fail("Não foi possível atualizar o perfil.", error: "AUTH_PROFILE_UPDATE_FAILED"));
        }
    }

    private int? GetCurrentUserId() =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
            ? userId
            : null;
}
