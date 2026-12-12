using Taskly.Domain.Tasks;

namespace Taskly.Infrastructure.Storage;

public class TaskStorage
{
    private readonly List<TaskItem> _tasks = new();

    public void AddTask(TaskItem task) => _tasks.Add(task);

    public TaskItem GetTask(Guid taskId) =>
        _tasks.FirstOrDefault(t => t.Id == taskId)
        ?? throw new KeyNotFoundException("Задание не найдено.");

    public IReadOnlyList<TaskItem> GetByAssignee(Guid employeeId) =>
        _tasks.Where(t => t.AssigneeId == employeeId).ToList();

    public IReadOnlyList<TaskItem> GetByCreator(Guid managerId) =>
        _tasks.Where(t => t.CreatorId == managerId).ToList();

    public IReadOnlyList<TaskItem> GetAll() => _tasks.ToList();
}
