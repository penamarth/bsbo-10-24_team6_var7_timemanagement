using Taskly.Domain.TimeTracking;

namespace Taskly.Application.TimeTracking.Specifications;

public interface ITimeEntrySpecification
{
    bool IsSatisfiedBy(TimeEntry entry);
    string GetErrorMessage(TimeEntry entry);
}
