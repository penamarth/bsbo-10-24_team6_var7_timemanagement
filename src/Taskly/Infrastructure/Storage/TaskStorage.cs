using Taskly.Domain.Tasks;
using Taskly.Infrastructure.Logging;

namespace Taskly.Infrastructure.Storage;

public class TaskStorage
{
    private readonly List<TaskItem> _tasks = new();

    public void AddTask(TaskItem task)
    {
        using var _ = CallTrace.Enter($"TaskStorage.AddTask(\"{task.Title}\")");
        _tasks.Add(task);
    }

    public TaskItem GetTask(Guid taskId)
    {
        using var _ = CallTrace.Enter($"TaskStorage.GetTask({taskId})");
        return _tasks.FirstOrDefault(t => t.Id == taskId)
            ?? throw new KeyNotFoundException("Задание не найдено.");
    }

    public IReadOnlyList<TaskItem> GetByAssignee(Guid employeeId)
    {
        using var _ = CallTrace.Enter($"TaskStorage.GetByAssignee({employeeId})");
        return _tasks.Where(t => t.AssigneeId == employeeId).ToList();
    }

    public IReadOnlyList<TaskItem> GetByCreator(Guid managerId)
    {
        using var _ = CallTrace.Enter($"TaskStorage.GetByCreator({managerId})");
        return _tasks.Where(t => t.CreatorId == managerId).ToList();
    }

    public IReadOnlyList<TaskItem> GetAll() => _tasks.ToList();
}
