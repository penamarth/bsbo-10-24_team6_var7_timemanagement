using Taskly.Application.Users;
using Taskly.Domain.Users;
using Taskly.Infrastructure.Logging;
using Taskly.Infrastructure.Storage;

namespace Taskly.Application.Reporting;

public class WorkloadService
{
    private readonly TaskStorage _taskStorage;
    private readonly TimeEntryStorage _entryStorage;
    private readonly SessionService _session;

    public WorkloadService(TaskStorage taskStorage, TimeEntryStorage entryStorage, SessionService session)
    {
        _taskStorage = taskStorage;
        _entryStorage = entryStorage;
        _session = session;
    }

    public IReadOnlyList<WorkloadRow> GetWorkload(Guid employeeId, DateOnly weekStart)
    {
        using var _ = CallTrace.Enter($"WorkloadService.GetWorkload({employeeId}, weekStart={weekStart:dd.MM.yyyy})");
        try
        {
            _session.RequireRole(Role.MANAGER);

            var tasks = _taskStorage.GetByAssignee(employeeId);
            var entries = _entryStorage.GetByAuthorAndPeriod(employeeId, weekStart, weekStart.AddDays(6));

            return tasks
                .Select(task => new
                {
                    Task = task,
                    Entries = entries.Where(e => e.TaskId == task.Id).ToList()
                })
                .Where(x => x.Entries.Count > 0)
                .Select(x => new WorkloadRow(
                    x.Task.Title,
                    x.Task.Status,
                    x.Entries
                        .GroupBy(e => e.Date)
                        .ToDictionary(g => g.Key, g => g.Sum(e => e.Hours))))
                .ToList();
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            throw;
        }
    }
}
