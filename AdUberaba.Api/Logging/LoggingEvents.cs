using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;

namespace AdUberaba.Api.Logging;

public sealed class LoggingEvents
{
    public const int DefaultControllerEvent = 2000;

    private readonly IDictionary<string, int> _eventsIds = new Dictionary<string, int>
    {
        ["AdUberaba.Api.Controllers"] = DefaultControllerEvent
    };

    public void HandleLog(
        ILogger logger,
        Exception exception,
        object? logObject,
        string controllerNamespace)
    {
        var inputData = logObject is null
            ? "Não possui parâmetros de entrada"
            : JsonSerializer.Serialize(logObject, new JsonSerializerOptions
            {
                WriteIndented = true,
                ReferenceHandler = ReferenceHandler.IgnoreCycles
            });

        var eventId = _eventsIds.TryGetValue(controllerNamespace, out var configuredEventId)
            ? configuredEventId
            : DefaultControllerEvent;

        logger.LogError(
            new EventId(eventId, $"Exceção em {controllerNamespace}"),
            exception,
            "Dados de entrada no endpoint: {InputData}",
            inputData);
    }
}
