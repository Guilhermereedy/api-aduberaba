using System;
using System.Threading;
using System.Threading.Tasks;
using AdUberaba.Api.Dtos;

namespace AdUberaba.Api.Services.YoutubeService;

public interface IScheduleService
{
	// Task ScheduleVideoAsync(string videoId,DateTimeOffset scheduledAt,CancellationToken cancellationToken = default);
    public NextServiceDto? GetNext(DateTimeOffset nowUtc);
}
