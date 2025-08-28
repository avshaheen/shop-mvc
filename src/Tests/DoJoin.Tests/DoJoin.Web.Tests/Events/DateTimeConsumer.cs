using DoJoin.Services.Events;

namespace DoJoin.Tests.DoJoin.Web.Tests.Events;

public class DateTimeConsumer : IConsumer<DateTime>
{
    public Task HandleEventAsync(DateTime eventMessage)
    {
        DateTime = eventMessage;

        return Task.CompletedTask;
    }

    // For testing
    public static DateTime DateTime { get; set; }
}