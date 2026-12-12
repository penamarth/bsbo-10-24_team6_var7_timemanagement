using System.Collections.ObjectModel;
using Taskly.Application.Tasks;
using Taskly.Domain.Tasks;
using Taskly.Domain.Users;
using Taskly.Infrastructure.Logging;
using Taskly.Infrastructure.Storage;

namespace Taskly.Presentation.ViewModels;

public class CreateTaskViewModel : ViewModelBase
{
    private readonly TaskService _taskService;
    private readonly IDialogService _dialogs;

    private string _title = string.Empty;
    private string _description = string.Empty;
    private DateTime _deadline = DateTime.Today.AddDays(7);
    private User? _selectedAssignee;
    private string _errorMessage = string.Empty;

    public CreateTaskViewModel(TaskService taskService, UserStorage users, IDialogService dialogs)
    {
        _taskService = taskService;
        _dialogs = dialogs;

        foreach (var employee in users.GetEmployees())
            Employees.Add(employee);

        _selectedAssignee = Employees.FirstOrDefault();

        AddFileCommand = new RelayCommand(AddFile);
        RemoveFileCommand = new RelayCommand<string>(file =>
        {
            if (file is not null)
                Files.Remove(file);
        }, file => file is not null);
        SaveCommand = new RelayCommand(Save);
        CancelCommand = new RelayCommand(() => RequestClose?.Invoke(false));
    }

    public ObservableCollection<User> Employees { get; } = new();
    public ObservableCollection<string> Files { get; } = new();

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public DateTime Deadline
    {
        get => _deadline;
        set => SetProperty(ref _deadline, value);
    }

    public User? SelectedAssignee
    {
        get => _selectedAssignee;
        set => SetProperty(ref _selectedAssignee, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public TaskItem? CreatedTask { get; private set; }
    public Action<bool>? RequestClose { get; set; }

    public RelayCommand AddFileCommand { get; }
    public RelayCommand<string> RemoveFileCommand { get; }
    public RelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }

    private void AddFile()
    {
        foreach (var file in _dialogs.OpenFiles())
            Files.Add(file);
    }

    private void Save()
    {
        using var _ = CallTrace.Enter("GUI → CreateTaskViewModel.Save");
        ErrorMessage = string.Empty;
        if (SelectedAssignee is null)
        {
            ErrorMessage = "Выберите исполнителя.";
            return;
        }

        try
        {
            CreatedTask = _taskService.CreateTask(Title, Description, Deadline, SelectedAssignee.Id, Files.ToList());
            RequestClose?.Invoke(true);
        }
        catch (DuplicateTaskTitleException ex)
        {
            CallTrace.Error(ex);
            if (_dialogs.Confirm($"{ex.Message}\nСоздать задачу с таким названием?", "Возможный дубликат"))
            {
                CreatedTask = _taskService.CreateTask(Title, Description, Deadline, SelectedAssignee.Id, Files.ToList(), allowDuplicate: true);
                RequestClose?.Invoke(true);
            }
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            ErrorMessage = ex.Message;
        }
    }
}
