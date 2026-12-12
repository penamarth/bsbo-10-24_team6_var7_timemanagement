using Taskly.Domain.TimeTracking;

namespace Taskly.Infrastructure.Storage;

public class TimeEntryStorage
{
    private readonly List<TimeEntry> _entries = new();

    public void AddEntry(TimeEntry entry) => _entries.Add(entry);

    public void RemoveEntry(Guid entryId) =>
        _entries.RemoveAll(e => e.Id == entryId);

    public IReadOnlyList<TimeEntry> GetByTask(Guid taskId) =>
        _entries.Where(e => e.TaskId == taskId).ToList();

    public IReadOnlyList<TimeEntry> GetByAuthorAndDate(Guid authorId, DateOnly date) =>
        _entries.Where(e => e.AuthorId == authorId && e.Date == date).ToList();

    public IReadOnlyList<TimeEntry> GetByAuthorAndPeriod(Guid authorId, DateOnly from, DateOnly to) =>
        _entries.Where(e => e.AuthorId == authorId && e.Date >= from && e.Date <= to).ToList();

    public IReadOnlyList<TimeEntry> GetByPeriod(DateOnly from, DateOnly to) =>
        _entries.Where(e => e.Date >= from && e.Date <= to).ToList();
}
