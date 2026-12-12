namespace Taskly.Domain.Tasks;

public interface ITaskState
{
    string Name { get; }
    void Activate(TaskItem task);
    void Complete(TaskItem task);
    bool CanLogTime();
}
