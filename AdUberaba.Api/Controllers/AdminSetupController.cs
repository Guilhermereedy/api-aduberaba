using AdUberaba.Api.Dtos;
using AdUberaba.Api.Logging;
using AdUberaba.Api.Models;
using Aduberaba.Data.Entities;
using Aduberaba.Data.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace AdUberaba.Api.Controllers;

[ApiController]
[Route("api/setup/admin")]
public sealed class AdminSetupController : ControllerBase
{
    private static readonly SemaphoreSlim BootstrapLock = new(1, 1);
    private readonly IUsers _users;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<AdminSetupController> _logger;
    private readonly LoggingEvents loggingEvents = new();

    public AdminSetupController(
        IUsers users,
        IHostEnvironment environment,
        ILogger<AdminSetupController> logger)
    {
        _users = users;
        _environment = environment;
        _logger = logger;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<ResponseModel>> GetStatus(CancellationToken cancellationToken)
    {
        if (!IsLocalDevelopmentRequest())
        {
            return Ok(ResponseModel.Complete(data: new { available = false }));
        }

        try
        {
            var available = !await _users.HasAnyAdminAsync(cancellationToken);
            return Ok(ResponseModel.Complete(data: new { available }));
        }
        catch (Exception exception)
        {
            loggingEvents.HandleLog(_logger, exception, null, typeof(AdminSetupController).Namespace!);
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                ResponseModel.Fail("Não foi possível verificar a configuração inicial.", error: "ADMIN_SETUP_STATUS_FAILED"));
        }
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult<ResponseModel>> CreateFirstAdmin(
        BootstrapAdminRequest request,
        CancellationToken cancellationToken)
    {
        if (!IsLocalDevelopmentRequest())
        {
            return NotFound();
        }

        await BootstrapLock.WaitAsync(cancellationToken);
        try
        {
            if (await _users.HasAnyAdminAsync(cancellationToken))
            {
                return Conflict(ResponseModel.Warning("A configuração inicial já foi concluída."));
            }

            var username = request.Username.Trim();
            var email = request.Email.Trim();
            if (await _users.GetByCredentialAsync(username, cancellationToken) is not null ||
                await _users.GetByEmailAsync(email, cancellationToken) is not null)
            {
                return Conflict(ResponseModel.Warning("O usuário ou e-mail informado já está cadastrado."));
            }

            var administrator = new User
            {
                Username = username,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = "admin",
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                IsActive = true
            };

            await _users.AddAsync(administrator, cancellationToken);
            await _users.SaveChangesAsync(cancellationToken);

            return StatusCode(
                StatusCodes.Status201Created,
                ResponseModel.Complete(
                    "Administrador inicial criado. Faça login para cadastrar os ministros.",
                    new UserProfileDto(
                        administrator.Id,
                        administrator.Username,
                        administrator.Email,
                        administrator.FirstName,
                        administrator.LastName,
                        administrator.Phone,
                        administrator.Cargo)));
        }
        catch (Exception exception)
        {
            loggingEvents.HandleLog(_logger, exception, null, typeof(AdminSetupController).Namespace!);
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                ResponseModel.Fail("Não foi possível criar o administrador inicial.", error: "ADMIN_SETUP_FAILED"));
        }
        finally
        {
            BootstrapLock.Release();
        }
    }

    private bool IsLocalDevelopmentRequest() =>
        _environment.IsDevelopment() &&
        HttpContext.Connection.RemoteIpAddress is { } remoteAddress &&
        IPAddress.IsLoopback(remoteAddress);
}
