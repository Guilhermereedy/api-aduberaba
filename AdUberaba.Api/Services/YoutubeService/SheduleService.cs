using System;
using System.Linq;
using AdUberaba.Api.Dtos;
using AdUberaba.Api.Services.YoutubeService;
using Microsoft.Extensions.Options;

namespace AdUberaba.Api.Services;

public class ScheduleService : IScheduleService
{
    // Windows e Linux usam IDs diferentes para o mesmo fuso (Brasília).
    private static readonly string[] BrasiliaTimeZoneIds =
    {
        "America/Sao_Paulo",
        "E. South America Standard Time"
    };

    private readonly ScheduleOptions _options;
    private readonly TimeZoneInfo _timeZone;

    public ScheduleService(IOptions<ScheduleOptions> options)
    {
        _options = options.Value;
        _timeZone = ResolveTimeZone();
    }

    public NextServiceDto? GetNext(DateTimeOffset nowUtc)
    {
        var nowLocal = TimeZoneInfo.ConvertTime(nowUtc, _timeZone).DateTime;

        return _options.Services
            .Select(item => ToNextOccurrence(item, nowLocal))
            .OrderBy(occurrence => occurrence.Start)
            .FirstOrDefault();
    }

    private NextServiceDto ToNextOccurrence(ScheduleItem item, DateTime nowLocal)
    {
        var daysAhead = ((int)item.Day - (int)nowLocal.DayOfWeek + 7) % 7;
        var start = nowLocal.Date.AddDays(daysAhead) + item.Time;
        var nextStart = start > nowLocal ? start : start.AddDays(7);
        var offset = _timeZone.GetUtcOffset(nextStart);

        return new NextServiceDto(item.Title, item.EventType, new DateTimeOffset(nextStart, offset));
    }

    private static TimeZoneInfo ResolveTimeZone()
    {
        var timeZone = TimeZoneInfo.GetSystemTimeZones()
            .FirstOrDefault(zone => BrasiliaTimeZoneIds.Contains(zone.Id));

        return timeZone ?? throw new InvalidOperationException("Fuso horário de Brasília não encontrado no sistema.");
    }
}