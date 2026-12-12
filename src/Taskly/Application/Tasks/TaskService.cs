using Taskly.Application.Users;
using Taskly.Domain.Tasks;
using Taskly.Domain.Users;
using Taskly.Infrastructure.Storage;

namespace Taskly.Application.Tasks;

public class TaskService
{
    private readonly TaskStorage _taskStorage;
    private readonly UserStorage _userStorage;
    private readonly SessionService _session;

    public TaskService(TaskStorage taskStorage, UserStorage userStorage, SessionService session)
    {
        _taskStorage = taskStorage;
        _userStorage = userStorage;
        _session = session;
    }

    public bool TitleExists(string title) =>
        _taskStorage.GetAll().Any(t => string.Equals(t.Title, title.Trim(), StringComparison.OrdinalIgnoreCase));

    public TaskItem CreateTask(string title, string description, DateTime deadline, Guid assigneeId, IReadOnlyList<string> files, bool allowDuplicate = false)
    {
        var creator = _session.RequireRole(Role.MANAGER);

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Название задачи обязательно для заполнения.", nameof(title));

        var assignee = _userStorage.GetUser(assigneeId);
        if (assignee.Role != Role.EMPLOYEE)
            throw new ArgumentException("Исполнителем может быть только сотрудник.", nameof(assigneeId));

        if (deadline.Date < DateTime.Today)
            throw new ArgumentException("Срок выполнения не может находиться в прошлом.", nameof(deadline));

        if (!allowDuplicate && TitleExists(title))
            throw new DuplicateTaskTitleException(title.Trim());

        var task = new TaskItem(title.Trim(), description?.Trim() ?? string.Empty, deadline, creator.Id, assignee.Id);
        foreach (var file in files)
        {
            if (!string.IsNullOrWhiteSpace(file))
                task.AddAttachment(new Attachment(file));
        }

        _taskStorage.AddTask(task);
        return task;
    }

    public IReadOnlyList<TaskItem> GetMyTasks()
    {
        var user = _session.GetCurrentUser();
        return _taskStorage.GetByAssignee(user.Id);
    }

    public IReadOnlyList<TaskItem> GetCreatedTasks()
    {
        var manager = _session.RequireRole(Role.MANAGER);
        return _taskStorage.GetByCreator(manager.Id);
    }

    public TaskItem GetTask(Guid taskId) => _taskStorage.GetTask(taskId);

    public void ActivateTask(Guid taskId) => _taskStorage.GetTask(taskId).Activate();

    public void CompleteTask(Guid taskId) => _taskStorage.GetTask(taskId).Complete();

    public void EditDescription(Guid taskId, string text) => _taskStorage.GetTask(taskId).EditDescription(text);

    public void AttachFile(Guid taskId, string filePath) =>
        _taskStorage.GetTask(taskId).AddAttachment(new Attachment(filePath));
}
