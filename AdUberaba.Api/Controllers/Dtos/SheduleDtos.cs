using System.Collections.Generic;

namespace AdUberaba.Api.Dtos;

public class ScheduleOptions
{
    public List<ScheduleItem> Services { get; set; } = new();
}

public class ScheduleItem
{
    public string Title { get; set; } = string.Empty;
    public string EventType { get; set; } = "worship";
    public DayOfWeek Day { get; set; }
    public TimeSpan Time { get; set; }
}