using Taskly.Application.TimeTracking.Specifications;
using Taskly.Application.Users;
using Taskly.Domain.TimeTracking;
using Taskly.Infrastructure.Logging;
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
        using var _ = CallTrace.Enter($"TimeTrackingService.LogTime(task={taskId}, date={date:dd.MM.yyyy}, hours={hours}, type={activityType})");
        try
        {
            var author = _session.GetCurrentUser();
            var task = _tasks.GetTask(taskId);

            if (!task.CanLogTime())
                throw new InvalidOperationException("Списывать время можно только на задание в работе.");
            CallTrace.WriteLine($"{"", 0}↳ TaskItem.CanLogTime() → true ({task.Status})");

            var entry = new TimeEntry(taskId, author.Id, date, hours, activityType);
            foreach (var spec in _specifications)
            {
                using var __ = CallTrace.Enter($"Проверка {spec.GetType().Name}");
                if (!spec.IsSatisfiedBy(entry))
                    throw new InvalidOperationException(spec.GetErrorMessage(entry));
            }

            _entries.AddEntry(entry);
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            throw;
        }
    }

    public void DeleteTimeEntry(Guid taskId, Guid entryId)
    {
        using var _ = CallTrace.Enter($"TimeTrackingService.DeleteTimeEntry(task={taskId}, entry={entryId})");
        try
        {
            var entry = _entries.GetByTask(taskId).FirstOrDefault(e => e.Id == entryId)
                ?? throw new KeyNotFoundException("Запись времени не найдена.");

            _session.RequireSelfOrManager(entry.AuthorId);

            _entries.RemoveEntry(entryId);
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            throw;
        }
    }

    public IReadOnlyList<TimeEntry> GetTimeEntries(Guid taskId)
    {
        using var _ = CallTrace.Enter($"TimeTrackingService.GetTimeEntries({taskId})");
        return _entries.GetByTask(taskId);
    }
}
