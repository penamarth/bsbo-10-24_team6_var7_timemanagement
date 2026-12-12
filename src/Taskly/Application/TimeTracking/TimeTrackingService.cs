using Taskly.Application.TimeTracking.Specifications;
using Taskly.Application.Users;
using Taskly.Domain.TimeTracking;
using Taskly.Domain.Users;
using Taskly.Infrastructure.Storage;

namespace Taskly.Application.TimeTracking;

public class TimeTrackingService
{
    private readonly TimeEntryStorage _entries;
    private readonly TaskStorage _tasks;
    private readonly SessionService _session;
    private readonly List<ITimeEntrySpecification> _specifications;

    public TimeTrackingService(TimeEntryStorage entries, TaskStorage tasks, SessionService session)
    {
        _entries = entries;
        _tasks = tasks;
        _session = session;
        _specifications = new List<ITimeEntrySpecification>
        {
            new PositiveHoursSpec(),
            new NotOlderThan3DaysSpec(),
            new DailyLimitSpec(_entries)
        };
    }

    public void LogTime(Guid taskId, DateOnly date, double hours, ActivityType activityType)
    {
        var author = _session.GetCurrentUser();
        var task = _tasks.GetTask(taskId);

        if (!task.CanLogTime())
            throw new InvalidOperationException("Списывать время можно только на задание в работе.");

        var entry = new TimeEntry(taskId, author.Id, date, hours, activityType);
        foreach (var spec in _specifications)
        {
            if (!spec.IsSatisfiedBy(entry))
                throw new InvalidOperationException(spec.GetErrorMessage(entry));
        }

        _entries.AddEntry(entry);
    }

    public void DeleteTimeEntry(Guid taskId, Guid entryId)
    {
        var currentUser = _session.GetCurrentUser();
        var entry = _entries.GetByTask(taskId).FirstOrDefault(e => e.Id == entryId)
            ?? throw new KeyNotFoundException("Запись времени не найдена.");

        if (entry.AuthorId != currentUser.Id && currentUser.Role != Role.MANAGER)
            throw new UnauthorizedAccessException("Можно удалить только собственную запись.");

        _entries.RemoveEntry(entryId);
    }

    public IReadOnlyList<TimeEntry> GetTimeEntries(Guid taskId) => _entries.GetByTask(taskId);
}
