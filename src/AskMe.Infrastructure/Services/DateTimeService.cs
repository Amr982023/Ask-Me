using AskMe.Application.Interfaces;

namespace AskMe.Infrastructure.Services;

public class DateTimeService : IDateTime
{
    public DateTime UtcNow => DateTime.UtcNow;
}
