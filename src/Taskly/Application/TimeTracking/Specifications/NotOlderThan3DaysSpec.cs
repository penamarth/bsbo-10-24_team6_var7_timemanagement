using Taskly.Domain.TimeTracking;

namespace Taskly.Application.TimeTracking.Specifications;

public class NotOlderThan3DaysSpec : ITimeEntrySpecification
{
    public bool IsSatisfiedBy(TimeEntry entry) =>
        entry.Date >= DateOnly.FromDateTime(DateTime.Today).AddDays(-3);

    public string GetErrorMessage(TimeEntry entry) =>
        "Время можно списывать не более чем за 3 последних дня.";
}
