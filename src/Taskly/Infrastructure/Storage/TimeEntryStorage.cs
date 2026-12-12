using Taskly.Domain.TimeTracking;
using Taskly.Infrastructure.Logging;

namespace Taskly.Infrastructure.Storage;

public class TimeEntryStorage
{
    private readonly List<TimeEntry> _entries = new();

    public void AddEntry(TimeEntry entry)
    {
        using var _ = CallTrace.Enter($"TimeEntryStorage.AddEntry({entry.Hours} ч)");
        _entries.Add(entry);
    }

    public void RemoveEntry(Guid entryId)
    {
        using var _ = CallTrace.Enter($"TimeEntryStorage.RemoveEntry({entryId})");
        _entries.RemoveAll(e => e.Id == entryId);
    }

    public IReadOnlyList<TimeEntry> GetByTask(Guid taskId)
    {
        using var _ = CallTrace.Enter($"TimeEntryStorage.GetByTask({taskId})");
        return _entries.Where(e => e.TaskId == taskId).ToList();
    }

    public IReadOnlyList<TimeEntry> GetByAuthorAndDate(Guid authorId, DateOnly date)
    {
        using var _ = CallTrace.Enter($"TimeEntryStorage.GetByAuthorAndDate({authorId}, {date:dd.MM.yyyy})");
        return _entries.Where(e => e.AuthorId == authorId && e.Date == date).ToList();
    }

    public IReadOnlyList<TimeEntry> GetByAuthorAndPeriod(Guid authorId, DateOnly from, DateOnly to)
    {
        using var _ = CallTrace.Enter($"TimeEntryStorage.GetByAuthorAndPeriod({authorId}, {from:dd.MM}–{to:dd.MM})");
        return _entries.Where(e => e.AuthorId == authorId && e.Date >= from && e.Date <= to).ToList();
    }

    public IReadOnlyList<TimeEntry> GetByPeriod(DateOnly from, DateOnly to)
    {
        using var _ = CallTrace.Enter($"TimeEntryStorage.GetByPeriod({from:dd.MM}–{to:dd.MM})");
        return _entries.Where(e => e.Date >= from && e.Date <= to).ToList();
    }
}
