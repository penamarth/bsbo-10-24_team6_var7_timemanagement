using Taskly.Domain.TimeTracking;

namespace Taskly.Presentation.ViewModels;

public class TimeEntryRowViewModel
{
    public Guid Id { get; }
    public DateOnly Date { get; }
    public ActivityType ActivityType { get; }
    public double Hours { get; }
    public string AuthorName { get; }

    public TimeEntryRowViewModel(TimeEntry entry, string authorName)
    {
        Id = entry.Id;
        Date = entry.Date;
        ActivityType = entry.ActivityType;
        Hours = entry.Hours;
        AuthorName = authorName;
    }
}
