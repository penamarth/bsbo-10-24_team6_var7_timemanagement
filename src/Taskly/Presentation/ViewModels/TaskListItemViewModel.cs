using Taskly.Domain.Tasks;

namespace Taskly.Presentation.ViewModels;

public class TaskListItemViewModel
{
    public TaskItem Task { get; }
    public string Title => Task.Title;
    public string Status => Task.Status;
    public DateTime Deadline => Task.Deadline;
    public string AssigneeName { get; }

    public TaskListItemViewModel(TaskItem task, string assigneeName)
    {
        Task = task;
        AssigneeName = assigneeName;
    }
}
