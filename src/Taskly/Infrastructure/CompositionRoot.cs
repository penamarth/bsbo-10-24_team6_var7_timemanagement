using Taskly.Application.Reporting;
using Taskly.Application.Tasks;
using Taskly.Application.TimeTracking;
using Taskly.Application.Users;
using Taskly.Infrastructure.Storage;

namespace Taskly.Infrastructure;

public class CompositionRoot
{
    public UserStorage Users { get; }
    public SessionService Session { get; }
    public TaskService Tasks { get; }
    public TimeTrackingService TimeTracking { get; }
    public WorkloadService Workload { get; }
    public ReportService Reports { get; }

    public CompositionRoot()
    {
        var (users, tasks, entries) = SeedData.Create();
        Users = users;
        Session = new SessionService(Users);
        Tasks = new TaskService(tasks, Users, Session);
        TimeTracking = new TimeTrackingService(entries, tasks, Session);
        Workload = new WorkloadService(tasks, entries, Session);
        Reports = new ReportService(tasks, entries, Users, Session);
    }
}
