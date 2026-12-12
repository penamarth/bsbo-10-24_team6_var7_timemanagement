using Taskly.Application.Users;
using Taskly.Domain.Users;
using Taskly.Infrastructure.Logging;
using Taskly.Infrastructure.Storage;

namespace Taskly.Application.Reporting;

public class ReportService
{
    private readonly TaskStorage _taskStorage;
    private readonly TimeEntryStorage _entryStorage;
    private readonly UserStorage _userStorage;
    private readonly SessionService _session;

    public ReportService(TaskStorage taskStorage, TimeEntryStorage entryStorage, UserStorage userStorage, SessionService session)
    {
        _taskStorage = taskStorage;
        _entryStorage = entryStorage;
        _userStorage = userStorage;
        _session = session;
    }

    public Report Generate(DateOnly from, DateOnly to, Guid? employeeId)
    {
        using var _ = CallTrace.Enter($"ReportService.Generate({from:dd.MM.yyyy}–{to:dd.MM.yyyy}, employee={employeeId})");
        try
        {
            _session.RequireRole(Role.MANAGER);

            if (from > to)
                throw new ArgumentException("Дата начала периода не может быть позже даты окончания.");

            var entries = employeeId.HasValue
                ? _entryStorage.GetByAuthorAndPeriod(employeeId.Value, from, to)
                : _entryStorage.GetByPeriod(from, to);

            var rows = entries
                .GroupBy(e => e.TaskId)
                .Select(g => new ReportRow(_taskStorage.GetTask(g.Key).Title, g.Sum(e => e.Hours)))
                .OrderByDescending(r => r.Hours)
                .ToList();

            var employeeName = employeeId.HasValue
                ? _userStorage.GetUser(employeeId.Value).Name
                : "Все сотрудники";

            return new Report(employeeName, from, to, rows);
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            throw;
        }
    }
}
