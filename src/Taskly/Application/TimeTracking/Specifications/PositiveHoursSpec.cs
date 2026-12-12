using Taskly.Domain.TimeTracking;

namespace Taskly.Application.TimeTracking.Specifications;

public class PositiveHoursSpec : ITimeEntrySpecification
{
    public bool IsSatisfiedBy(TimeEntry entry) =>
        entry.Hours > 0 && !double.IsNaN(entry.Hours) && !double.IsInfinity(entry.Hours);

    public string GetErrorMessage(TimeEntry entry) =>
        "Количество часов должно быть положительным числом.";
}
