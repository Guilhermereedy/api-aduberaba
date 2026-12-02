using AdUberaba.Api.Data;
using Microsoft.AspNetCore.Mvc;

namespace AdUberaba.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly AdUberabaContext _context;
        private readonly ILogger<HealthController> _logger;

        public HealthController(
            AdUberabaContext context,
            ILogger<HealthController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("database")]
        public async Task<IActionResult> CheckDatabase(
            CancellationToken cancellationToken)
        {
            try
            {
                var canConnect = await _context.Database
                    .CanConnectAsync(cancellationToken);

                if (!canConnect)
                {
                    return StatusCode(503, new
                    {
                        success = false,
                        message = "Não foi possível conectar ao SQL Server."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "API conectada ao SQL Server."
                });
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Erro ao verificar a conexão com o SQL Server."
                );

                return StatusCode(503, new
                {
                    success = false,
                    message = "Falha ao acessar o banco de dados."
                });
            }
        }
    }
}