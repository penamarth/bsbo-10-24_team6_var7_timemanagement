namespace Taskly.Domain.TimeTracking;

public class TimeEntry
{
    public Guid Id { get; }
    public Guid TaskId { get; }
    public Guid AuthorId { get; }
    public DateOnly Date { get; }
    public double Hours { get; }
    public ActivityType ActivityType { get; }

    public TimeEntry(Guid taskId, Guid authorId, DateOnly date, double hours, ActivityType activityType)
    {
        Id = Guid.NewGuid();
        TaskId = taskId;
        AuthorId = authorId;
        Date = date;
        Hours = hours;
        ActivityType = activityType;
    }
}
