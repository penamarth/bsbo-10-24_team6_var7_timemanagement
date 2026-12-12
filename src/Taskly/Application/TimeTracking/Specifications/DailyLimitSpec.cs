using Taskly.Domain.TimeTracking;
using Taskly.Infrastructure.Logging;
using Taskly.Infrastructure.Storage;

namespace Taskly.Application.TimeTracking.Specifications;

public class DailyLimitSpec : ITimeEntrySpecification
{
    private readonly TimeEntryStorage _entries;

    public double MaxHoursPerDay { get; }

    public DailyLimitSpec(TimeEntryStorage entries, double maxHoursPerDay = 8.0)
    {
        _entries = entries;
        MaxHoursPerDay = maxHoursPerDay;
    }

    public bool IsSatisfiedBy(TimeEntry entry)
    {
        var used = GetUsedHours(entry);
        CallTrace.WriteLine($"{"", 0}↳ За день уже списано {used:0.##} ч + {entry.Hours:0.##} ч (лимит {MaxHoursPerDay:0.##} ч)");
        return used + entry.Hours <= MaxHoursPerDay;
    }

    public string GetErrorMessage(TimeEntry entry)
    {
        var remaining = Math.Max(0, MaxHoursPerDay - GetUsedHours(entry));
        return $"За эту дату можно списать еще {remaining:0.##} ч.";
    }

    private double GetUsedHours(TimeEntry entry) =>
        _entries.GetByAuthorAndDate(entry.AuthorId, entry.Date).Sum(e => e.Hours);
}
