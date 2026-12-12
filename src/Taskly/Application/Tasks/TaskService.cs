using Taskly.Application.Users;
using Taskly.Domain.Tasks;
using Taskly.Domain.Users;
using Taskly.Infrastructure.Logging;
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
        using var _ = CallTrace.Enter($"TaskService.CreateTask(\"{title}\", deadline={deadline:dd.MM.yyyy}, files={files.Count})");
        try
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
            CallTrace.WriteLine($"{"", 0}↳ Создан TaskItem (начальное состояние: {task.Status})");

            foreach (var file in files)
            {
                if (!string.IsNullOrWhiteSpace(file))
                    task.AddAttachment(new Attachment(file));
            }

            _taskStorage.AddTask(task);
            return task;
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            throw;
        }
    }

    public IReadOnlyList<TaskItem> GetMyTasks()
    {
        using var _ = CallTrace.Enter("TaskService.GetMyTasks()");
        try
        {
            var user = _session.GetCurrentUser();
            return _taskStorage.GetByAssignee(user.Id);
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            throw;
        }
    }

    public IReadOnlyList<TaskItem> GetCreatedTasks()
    {
        using var _ = CallTrace.Enter("TaskService.GetCreatedTasks()");
        try
        {
            var manager = _session.RequireRole(Role.MANAGER);
            return _taskStorage.GetByCreator(manager.Id);
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            throw;
        }
    }

    public TaskItem GetTask(Guid taskId)
    {
        using var _ = CallTrace.Enter($"TaskService.GetTask({taskId})");
        return _taskStorage.GetTask(taskId);
    }

    public void ActivateTask(Guid taskId)
    {
        using var _ = CallTrace.Enter($"TaskService.ActivateTask({taskId})");
        try
        {
            var task = _taskStorage.GetTask(taskId);
            CallTrace.WriteLine($"{"", 0}↳ TaskItem.Activate() — состояние: {task.Status}");
            task.Activate();
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            throw;
        }
    }

    public void CompleteTask(Guid taskId)
    {
        using var _ = CallTrace.Enter($"TaskService.CompleteTask({taskId})");
        try
        {
            var task = _taskStorage.GetTask(taskId);
            CallTrace.WriteLine($"{"", 0}↳ TaskItem.Complete() — состояние: {task.Status}");
            task.Complete();
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            throw;
        }
    }

    public void EditDescription(Guid taskId, string text)
    {
        using var _ = CallTrace.Enter($"TaskService.EditDescription({taskId})");
        _taskStorage.GetTask(taskId).EditDescription(text);
    }

    public void AttachFile(Guid taskId, string filePath)
    {
        using var _ = CallTrace.Enter($"TaskService.AttachFile({taskId}, \"{filePath}\")");
        _taskStorage.GetTask(taskId).AddAttachment(new Attachment(filePath));
    }
}
