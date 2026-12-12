using System.Collections.ObjectModel;
using System.Windows.Input;
using Taskly.Application.Tasks;
using Taskly.Application.TimeTracking;
using Taskly.Domain.Tasks;
using Taskly.Infrastructure.Storage;

namespace Taskly.Presentation.ViewModels;

public class TasksViewModel : ViewModelBase
{
    private readonly TaskService _taskService;
    private readonly UserStorage _users;
    private readonly IDialogService _dialogs;
    private readonly bool _showCreated;

    private TaskItem? _selectedTask;
    private string _editedDescription = string.Empty;
    private string _errorMessage = string.Empty;
    private string _emptyMessage = string.Empty;

    public TasksViewModel(TaskService taskService, TimeTrackingService timeTrackingService, UserStorage users, IDialogService dialogs, bool showCreated = false)
    {
        _taskService = taskService;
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
    public bool CanCreateTask => _showCreated;
    public TimeTrackingViewModel TimeTracking { get; }

    public ObservableCollection<TaskItem> Tasks { get; } = new();

    public TaskItem? SelectedTask
    {
        get => _selectedTask;
        set
        {
            if (SetProperty(ref _selectedTask, value))
            {
                EditedDescription = value?.Description ?? string.Empty;
                ErrorMessage = string.Empty;
                TimeTracking.Load(value);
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
    public DateTime? SelectedDeadline => SelectedTask?.Deadline;
    public IReadOnlyList<Attachment> SelectedAttachments => SelectedTask?.Attachments ?? Array.Empty<Attachment>();
    public bool HasSelectedTask => SelectedTask is not null;

    public RelayCommand ActivateCommand { get; }
    public RelayCommand CompleteCommand { get; }
    public RelayCommand SaveDescriptionCommand { get; }
    public RelayCommand AttachFileCommand { get; }
    public RelayCommand CreateTaskCommand { get; }

    public void Reload()
    {
        Tasks.Clear();
        var items = _showCreated ? _taskService.GetCreatedTasks() : _taskService.GetMyTasks();
        foreach (var item in items)
            Tasks.Add(item);

        EmptyMessage = Tasks.Count == 0 ? "Нет назначенных заданий." : string.Empty;
        SelectedTask = Tasks.FirstOrDefault();
    }

    private void ActivateTask() => ExecuteOnSelected(() => _taskService.ActivateTask(SelectedTask!.Id));
    private void CompleteTask() => ExecuteOnSelected(() => _taskService.CompleteTask(SelectedTask!.Id));

    private void SaveDescription() => ExecuteOnSelected(() =>
    {
        _taskService.EditDescription(SelectedTask!.Id, EditedDescription);
        SelectedTask = _taskService.GetTask(SelectedTask.Id);
    });

    private void AttachFile() => ExecuteOnSelected(() =>
    {
        var files = _dialogs.OpenFiles();
        foreach (var file in files)
            _taskService.AttachFile(SelectedTask!.Id, file);

        if (files.Length > 0)
            NotifyCardPropertiesChanged();
    });

    private void OpenCreateTask()
    {
        var vm = new CreateTaskViewModel(_taskService, _users, _dialogs);
        _dialogs.ShowCreateTaskDialog(vm);
        if (vm.CreatedTask is not null)
            Reload();
    }

    private void ExecuteOnSelected(Action action)
    {
        ErrorMessage = string.Empty;
        if (SelectedTask is null)
            return;

        try
        {
            action();
            NotifyCardPropertiesChanged();
            TimeTracking.Load(SelectedTask);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    private void NotifyCardPropertiesChanged()
    {
        OnPropertyChanged(nameof(SelectedTitle));
        OnPropertyChanged(nameof(SelectedStatus));
        OnPropertyChanged(nameof(SelectedDeadline));
        OnPropertyChanged(nameof(SelectedAttachments));
        OnPropertyChanged(nameof(HasSelectedTask));
        CommandManager.InvalidateRequerySuggested();
    }
}
