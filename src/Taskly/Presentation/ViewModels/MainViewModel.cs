using System.Collections.ObjectModel;
using Taskly.Domain.Users;
using Taskly.Infrastructure;
using Taskly.Infrastructure.Logging;

namespace Taskly.Presentation.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly CompositionRoot _root;
    private readonly IDialogService _dialogs;
    private User? _selectedUser;
    private ViewModelBase? _currentViewModel;

    public MainViewModel(CompositionRoot root, IDialogService dialogs)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(dialogs);

        _root = root;
        _dialogs = dialogs;

        CallTrace.WriteLine($"=== Запуск Taskly | лог вызовов: {CallTrace.FilePath} ===");

        foreach (var user in root.Users.GetAll())
            Users.Add(user);

        ShowMyTasksCommand = new RelayCommand(() =>
        {
            using var _ = CallTrace.Enter("GUI → MainViewModel.ShowMyTasks");
            CurrentViewModel = CreateTasksViewModel(_dialogs, showCreated: false);
        });
        ShowCreatedTasksCommand = new RelayCommand(() =>
        {
            using var _ = CallTrace.Enter("GUI → MainViewModel.ShowCreatedTasks");
            if (!EnsureManagerAccess())
                return;
            CurrentViewModel = CreateTasksViewModel(_dialogs, showCreated: true);
        });
        ShowWorkloadCommand = new RelayCommand(() =>
        {
            using var _ = CallTrace.Enter("GUI → MainViewModel.ShowWorkload");
            if (!EnsureManagerAccess())
                return;
            CurrentViewModel = new WorkloadViewModel(_root.Workload, _root.Users);
        });
        ShowReportsCommand = new RelayCommand(() =>
        {
            using var _ = CallTrace.Enter("GUI → MainViewModel.ShowReports");
            if (!EnsureManagerAccess())
                return;
            CurrentViewModel = new ReportsViewModel(_root.Reports, _root.Users);
        });

        _selectedUser = Users.FirstOrDefault();
        if (_selectedUser is not null)
            _root.Session.Login(_selectedUser.Id);

        CurrentViewModel = CreateTasksViewModel(_dialogs, showCreated: false);
    }

    public ObservableCollection<User> Users { get; } = new();

    public User? SelectedUser
    {
        get => _selectedUser;
        set
        {
            if (SetProperty(ref _selectedUser, value) && value is not null)
            {
                using var _ = CallTrace.Enter($"GUI → MainViewModel.SelectedUser = {value.Name}");
                _root.Session.Login(value.Id);
                OnPropertyChanged(nameof(IsManager));
                OnPropertyChanged(nameof(RoleText));
                CurrentViewModel = CreateTasksViewModelForCurrentUser();
            }
        }
    }

    public ViewModelBase? CurrentViewModel
    {
        get => _currentViewModel;
        private set => SetProperty(ref _currentViewModel, value);
    }

    public bool IsManager => SelectedUser?.Role == Role.MANAGER;
    public string RoleText => IsManager ? "Роль: Руководитель" : "Роль: Сотрудник";

    public RelayCommand ShowMyTasksCommand { get; }
    public RelayCommand ShowCreatedTasksCommand { get; }
    public RelayCommand ShowWorkloadCommand { get; }
    public RelayCommand ShowReportsCommand { get; }

    private TasksViewModel CreateTasksViewModel(IDialogService dialogs, bool showCreated) =>
        new(_root.Tasks, _root.TimeTracking, _root.Session, _root.Users, dialogs, showCreated);

    private ViewModelBase CreateTasksViewModelForCurrentUser() =>
        CreateTasksViewModel(_dialogs, showCreated: false);

    private bool EnsureManagerAccess()
    {
        try
        {
            _root.Session.RequireRole(Role.MANAGER);
            return true;
        }
        catch (Exception ex)
        {
            CallTrace.Error(ex);
            _dialogs.ShowWarning(ex.Message);
            return false;
        }
    }
}
