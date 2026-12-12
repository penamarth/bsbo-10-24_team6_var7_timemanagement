using System.Collections.ObjectModel;
using System.Windows.Input;
using Taskly.Application.Tasks;
using Taskly.Application.TimeTracking;
using Taskly.Application.Users;
using Taskly.Domain.Tasks;
using Taskly.Domain.Users;
using Taskly.Infrastructure.Logging;
using Taskly.Infrastructure.Storage;

namespace Taskly.Presentation.ViewModels;

public class TasksViewModel : ViewModelBase
{
    private readonly TaskService _taskService;
    private readonly SessionService _session;
    private readonly UserStorage _users;
    private readonly IDialogService _dialogs;
    private readonly bool _showCreated;

    private TaskListItemViewModel? _selectedTask;
    private string _editedDescription = string.Empty;
    private string _errorMessage = string.Empty;
    private string _emptyMessage = string.Empty;

    public TasksViewModel(TaskService taskService, TimeTrackingService timeTrackingService, SessionService session, UserStorage users, IDialogService dialogs, bool showCreated = false)
    {
        _taskService = taskService;
        _session = session;
        _users = users;
        _dialogs = dialogs;
        _showCreated = showCreated;

        TimeTracking = new TimeTrackingViewModel(timeTrackingService, users);
        Header = showCreated ? "Созданные мной задания" : "Мои задания";

        ActivateCommand = new RelayCommand(ActivateTask, () => SelectedTask is not null);
        CompleteCommand = new RelayCommand(CompleteTask, () => SelectedTask is not null);
        SaveDescriptionCommand = new RelayCommand(SaveDescription, () => SelectedTask is not null);
        AttachFileCommand = new RelayCommand(AttachFile, () => SelectedTask is not null);
        CreateTaskCommand = new RelayCommand(OpenCreateTask);

        Reload();
    }

    public string Header { get; }
    public TimeTrackingViewModel TimeTracking { get; }

    public ObservableCollection<TaskListItemViewModel> Tasks { get; } = new();

    public TaskListItemViewModel? SelectedTask
    {
        get => _selectedTask;
        set
        {
            if (SetProperty(ref _selectedTask, value))
            {
                using var _ = CallTrace.Enter($"GUI → TasksViewModel.SelectedTask = {value?.Title ?? "null"}");
                EditedDescription = value?.Task.Description ?? string.Empty;
                ErrorMessage = string.Empty;
                TimeTracking.Load(value?.Task);
                NotifyCardPropertiesChanged();
            }
        }
    }

    public string EditedDescription
    {
        get => _editedDescription;
        set => SetProperty(ref _editedDescription, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public string EmptyMessage
    {
        get => _emptyMessage;
        private set => SetProperty(ref _emptyMessage, value);
    }

    public string SelectedTitle => SelectedTask?.Title ?? "Выберите задание из списка";
    public string SelectedStatus => SelectedTask?.Status ?? string.Empty;
    public string SelectedAssigneeName => SelectedTask?.AssigneeName ?? string.Empty;
    public DateTime? SelectedDeadline => SelectedTask?.Deadline;
    public IReadOnlyList<Attachment> SelectedAttachments => SelectedTask?.Task.Attachments ?? Array.Empty<Attachment>();
    public bool HasSelectedTask => SelectedTask is not null;

    public RelayCommand ActivateCommand { get; }
    public RelayCommand CompleteCommand { get; }
    public RelayCommand SaveDescriptionCommand { get; }
    public RelayCommand AttachFileCommand { get; }
    public RelayCommand CreateTaskCommand { get; }

    public void Reload()
    {
        using var _ = CallTrace.Enter($"TasksViewModel.Reload(showCreated={_showCreated})");
        Tasks.Clear();
        EmptyMessage = string.Empty;
        ErrorMessage = string.Empty;

        try
        {
            var items = _showCreated ? _taskService.GetCreatedTasks() : _taskService.GetMyTasks();
            foreach (var item in items)
            {
                var assigneeName = _users.GetUser(item.AssigneeId).Name;
                Tasks.Add(new TaskListItemViewModel(item, assigneeName));
            }

            EmptyMessage = Tasks.Count == 0 ? "Нет назначенных заданий." : string.Empty;
            SelectedTask = Tasks.FirstOrDefault();
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            ErrorMessage = ex.Message;
            SelectedTask = null;
        }
    }

    private void ActivateTask() => ExecuteOnSelected("ActivateTask", () => _taskService.ActivateTask(SelectedTask!.Task.Id));
    private void CompleteTask() => ExecuteOnSelected("CompleteTask", () => _taskService.CompleteTask(SelectedTask!.Task.Id));

    private void SaveDescription() => ExecuteOnSelected("EditDescription", () =>
    {
        _taskService.EditDescription(SelectedTask!.Task.Id, EditedDescription);
    });

    private void AttachFile() => ExecuteOnSelected("AttachFile", () =>
    {
        var files = _dialogs.OpenFiles();
        foreach (var file in files)
            _taskService.AttachFile(SelectedTask!.Task.Id, file);
    });

    private void OpenCreateTask()
    {
        using var _ = CallTrace.Enter("GUI → TasksViewModel.OpenCreateTask");
        try
        {
            _session.RequireRole(Role.MANAGER);
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            _dialogs.ShowWarning(ex.Message);
            return;
        }

        var vm = new CreateTaskViewModel(_taskService, _users, _dialogs);
        _dialogs.ShowCreateTaskDialog(vm);
        if (vm.CreatedTask is not null)
            Reload();
    }

    private void ExecuteOnSelected(string operation, Action action)
    {
        using var _ = CallTrace.Enter($"GUI → TasksViewModel.{operation}");
        ErrorMessage = string.Empty;
        if (SelectedTask is null)
            return;

        try
        {
            action();
            NotifyCardPropertiesChanged();
            TimeTracking.Load(SelectedTask.Task);
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            ErrorMessage = ex.Message;
        }
    }

    private void NotifyCardPropertiesChanged()
    {
        OnPropertyChanged(nameof(SelectedTitle));
        OnPropertyChanged(nameof(SelectedStatus));
        OnPropertyChanged(nameof(SelectedAssigneeName));
        OnPropertyChanged(nameof(SelectedDeadline));
        OnPropertyChanged(nameof(SelectedAttachments));
        OnPropertyChanged(nameof(HasSelectedTask));
        CommandManager.InvalidateRequerySuggested();
    }
}
